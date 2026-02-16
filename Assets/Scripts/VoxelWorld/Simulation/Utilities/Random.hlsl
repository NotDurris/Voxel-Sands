// This is an "include guard". It prevents the file from being included multiple times,
// which would cause function re-definition errors.
#ifndef RANDOM_HLSL
#define RANDOM_HLSL

float rand(float2 co)
{
  return (frac(sin(dot(co.xy, float2(12.2891, 78.233))) * 43758.5152)) * 1;
}

int randi(float2 co)
{
  return (frac(sin(dot(co.xy, float2(12.2891, 78.233))) * 43758.5152)) * 100;
}

#endif 