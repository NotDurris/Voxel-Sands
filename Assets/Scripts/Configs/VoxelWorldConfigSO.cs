using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "NewVoxelWorldConfig", menuName = "Configs/Variables Config")]
public class VoxelWorldConfigSO : ScriptableObject {
  [Header("World Size")]
  public int worldSize = 256;

  public int voxelCount { get { return worldSize * worldSize * worldSize; } }

  public int GetIndexFromPosition(int3 id) {
    return id.x + id.y * worldSize + id.z * worldSize * worldSize;
  }
}
