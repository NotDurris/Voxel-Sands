using UnityEngine;

[CreateAssetMenu(fileName = "NewStats", menuName = "Configs/Stats")]
public class StatsSO : ScriptableObject {
  public string currentFPS;
  public string currentFrameTime;
  public string voxelCount;
}
