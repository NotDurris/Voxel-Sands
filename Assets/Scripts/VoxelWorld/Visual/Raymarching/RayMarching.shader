Shader "VoxelRaymarcher" {
	Properties {
		_LightDir ("Light Direction", Vector) = (-1, -1, -1)
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }
		Blend SrcAlpha OneMinusSrcAlpha Cull Front

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 5.0

			#include "UnityCG.cginc"
			#include "../../Simulation/Utilities/VoxelUtilites.hlsl"

			StructuredBuffer<uint> _VoxelData;
			int _voxelWorldSize;
			float3 _BoundsMin;
			float3 _BoundsMax;

			struct appdata { float4 vertex : POSITION; };
			struct v2f { float4 pos : SV_POSITION; float3 worldPos : TEXCOORD0; };

			v2f vert(appdata v) {
				v2f o;
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.pos = UnityObjectToClipPos(v.vertex);
				return o;
			}

			// AABB Ray Intersection test. To ensure ray is inside region
			bool RayBoxIntersect(float3 rayOrigin, float3 rayDir, float3 boundsMin, float3 boundsMax, out float t_enter, out float t_exit) {
				float3 invDir = 1.0 / rayDir;
				float3 t0s = (boundsMin - rayOrigin) * invDir;
				float3 t1s = (boundsMax - rayOrigin) * invDir;

				float3 tmin = min(t0s, t1s);
				float3 tmax = max(t0s, t1s);

				t_enter = max(max(tmin.x, tmin.y), tmin.z);
				t_exit = min(min(tmax.x, tmax.y), tmax.z);

				return t_enter < t_exit && t_exit > 0;
			}

			int3 GetVoxelPositionFromWorld(float3 worldPos) {
				float3 uvw = (worldPos - _BoundsMin) / (_BoundsMax - _BoundsMin);
				return floor(uvw * _voxelWorldSize);
			}

			int getDataAtCoord(int3 coord) {
				if (any(coord < 0) || any(coord >= _voxelWorldSize)) {
					return 0;
				}
				int index = coord.x + coord.y * _voxelWorldSize + coord.z * _voxelWorldSize * _voxelWorldSize;
				return UnpackType(_VoxelData[index]);
			}

			int sampleDensityWorld(float3 worldPos) {
				return getDataAtCoord(GetVoxelPositionFromWorld(worldPos));
			}

			float4 GetColourFromVoxelType(int type){
					float3 diffuse = float3(0.5,0.5,0.5);
					float alpha = 1.0;
					switch(type){
						case(0):
							break;
						case(1): // Wood
							diffuse = float3(0.25,0.2,0.1);
							break;
						case(2): // Sand
							diffuse = float3(0.75, 0.7, 0.5);
							break;
						case(3): // Water
							diffuse = float3(0.45,0.5,1.0);
							alpha = 0.3;
							break;
						case(4): // Fire
							diffuse = float3(2.0,0.4,0.2);
							break;
						case(5): // Steam
							diffuse = float3(0.7,0.7,0.7);
							alpha = 0.5;
							break;
						case(6): // Smoke
							diffuse = float3(0.1, 0.1, 0.13);
							alpha = 1.0;
							break;
						default:
							diffuse = float3(1.0,0.0,1.0);
							break;
					}
					return float4(diffuse, alpha);
			}
	
			fixed4 frag(v2f i) : SV_Target {
				// Calculate entry and exit points for the ray
				float3 rayOrigin = _WorldSpaceCameraPos.xyz;
				float3 rayDir = normalize(i.worldPos - rayOrigin);
				float t_enter, t_exit;

				if (!RayBoxIntersect(rayOrigin, rayDir, _BoundsMin, _BoundsMax, t_enter, t_exit)) { discard; }

				t_enter = max(t_enter, 0.0);

				// Initialise Ray
				float3 currentRayPos = rayOrigin + rayDir * t_enter;
				int3 currentVoxelPos = GetVoxelPositionFromWorld(currentRayPos);
				float3 hitPos = int3(-1.0,-1.0,-1.0);

				float3 voxelSize = (_BoundsMax - _BoundsMin) / _voxelWorldSize;
				int3 step = sign(rayDir);
				float3 tDelta = abs(voxelSize / rayDir); 
				float3 corner = _BoundsMin + (currentVoxelPos + max(0, step)) * voxelSize;
				float3 tMax = abs((corner - currentRayPos) / rayDir);

				float3 normal = float3(0.3,0.3,0.3);
				float4 colour = float4(0.0,0.0,0.0,0.0);

				bool hit = false;
				bool inside = true;
				while(inside && !(colour.a == 1.0)){
					int voxelType = getDataAtCoord(currentVoxelPos);

					// colour based on voxel hit
					if (voxelType != 0 && colour.a < 1.0) {
						if(all(hitPos) == -1.0){
							hitPos = currentRayPos;
						}
						if(all(colour) == 0.0){
							colour = GetColourFromVoxelType(voxelType);
						}else{
							float4 newColour = GetColourFromVoxelType(voxelType);
							colour.rgb += newColour.rgb;
							colour.rgb *= 0.5;
							colour.a = newColour.a;
							if(colour.a >= 1.0) {
								colour.a = 1.0;
							}
						}
						hit = true;
					}

					if(hit && voxelType == 0 && colour.a == 1.0){
						break;
					}
						
					// continue traversal
					if (tMax.x < tMax.y) {
						if (tMax.x < tMax.z) {
							if(!hit) {
								normal = float3(-step.x,0.0,0.0);
							}
							currentVoxelPos.x += step.x;
							tMax.x += tDelta.x;
						} else {
							if(!hit){
								normal = float3(0.0,0.0,-step.z);
							}
							currentVoxelPos.z += step.z;
							tMax.z += tDelta.z;
						}
						} else {
							if (tMax.y < tMax.z) {
								if(!hit){
									normal = float3(0.0,-step.y,0.0);
								}
								currentVoxelPos.y += step.y;
								tMax.y += tDelta.y;
							} else {
								if(!hit){
									normal = float3(0.0,0.0,-step.z);
								}
								currentVoxelPos.z += step.z;
								tMax.z += tDelta.z;
							}
						}

						if(any(currentVoxelPos < 0) || any(currentVoxelPos >= _voxelWorldSize)) {
							inside = false;
							break;
						}
				}

				if (hit) {
					currentRayPos = hitPos;
					float ndotl = dot(normalize(normal), normalize(float3(1,1,1)));
					float3 shaded = lerp(colour.rgb * 0.5, colour.rgb,ndotl);	
					return float4(shaded, colour.a);
				}

				discard;
				return float4(0,0,0,0);
			}	
			ENDCG
		}
	}
}