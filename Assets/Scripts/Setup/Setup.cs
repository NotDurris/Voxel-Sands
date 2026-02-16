using UnityEngine;

public class Setup : MonoBehaviour {
  [SerializeField] private PlayerSettingsConfigSO playerSettings;
  private void Awake() {
    Application.targetFrameRate = playerSettings.targetFrameRate;
  }
}
