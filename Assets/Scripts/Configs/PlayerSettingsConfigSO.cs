using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerSettingsConfig", menuName = "Configs/Player Settings Config")]
public class PlayerSettingsConfigSO : ScriptableObject {
  [Header("CameraSettings")]
  [Range(0.1f, 1.0f)]
  public float panSensitivity;

  [Range(0.1f, 1f)]
  public float horizontalRotateSensitivity;

  [Range(0.1f,1f)]
  public float verticalRotateSensitivity;

  public bool invertedYAxis;

  [Range(0.01f, 0.1f)]
  public float zoomSensitivity;

  [Header("ApplicationSettings")]
  [Range(0,300)]
  public int targetFrameRate;
}
