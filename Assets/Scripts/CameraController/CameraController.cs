using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour {
  [Header("Inputs")]
  [SerializeField] private InputAction mouseDelta;
  [SerializeField] private InputAction panAction;
  [SerializeField] private InputAction rotateAction;
  [SerializeField] private InputAction zoomAction;

  [Header("References")]
  [SerializeField] private Transform cameraArm;
  [SerializeField] private Transform cameraTransform;

  [Header("Settings")]
  [SerializeField] private Vector3 offset;
  [SerializeField] private Vector3 bounds;
  [SerializeField] private Vector2 zoomBounds;
  [SerializeField] private Vector2 verticalRotationBounds;
  [SerializeField] private PlayerSettingsConfigSO playerSettings;

  private bool rotating;
  private bool panning;
  private Vector3 minBounds;
  private Vector3 maxBounds;
  private float xRotation;
  private float yRotation;
  private float zoomFactor;

  private void Start() {
    maxBounds = offset + bounds*0.5f;
    minBounds = offset - bounds*0.5f;
  }

  private void OnEnable() {
    mouseDelta.Enable();
    panAction.Enable();
    rotateAction.Enable();
    zoomAction.Enable();

    panAction.started += (InputAction.CallbackContext ctx) => panning = true;
    panAction.canceled += (InputAction.CallbackContext ctx) => panning = false;

    rotateAction.started += (InputAction.CallbackContext ctx) => rotating = true;
    rotateAction.canceled += (InputAction.CallbackContext ctx) => rotating = false;

    zoomAction.performed += (InputAction.CallbackContext ctx) => { 
      zoomFactor += ctx.ReadValue<float>() * playerSettings.zoomSensitivity;
      zoomFactor = Mathf.Clamp01(zoomFactor);

      cameraTransform.localPosition = new Vector3(0, 0, Mathf.Lerp(zoomBounds.x, zoomBounds.y, zoomFactor));
    };
  }

  private void OnDisable() {
    mouseDelta.Disable();
    panAction.Disable();
    rotateAction.Disable();
    zoomAction.Disable();
  }


  private void Update() {
    Vector2 deltaPosition = mouseDelta.ReadValue<Vector2>() * 0.4f;
    
    HandlePanning(deltaPosition * 0.01f);

    HandleRotation(deltaPosition);
  }

  private void HandlePanning(Vector2 deltaPosition) {
    if (!panning) return;
    Vector3 deltaPan = -cameraArm.transform.right * deltaPosition.x - cameraArm.transform.up * deltaPosition.y;

    transform.position += deltaPan * playerSettings.panSensitivity * ((1.0f - zoomFactor) + 1.0f);

    transform.position = new Vector3(
      Mathf.Clamp(transform.position.x, minBounds.x, maxBounds.x),
      Mathf.Clamp(transform.position.y, minBounds.y, maxBounds.y),
      Mathf.Clamp(transform.position.z, minBounds.z, maxBounds.z)
    );
  }

  private void HandleRotation(Vector2 deltaPosition) {
    if (!rotating) return;
    yRotation += deltaPosition.x * playerSettings.horizontalRotateSensitivity;

    xRotation += deltaPosition.y * playerSettings.verticalRotateSensitivity * (playerSettings.invertedYAxis ? 1 : -1);
    xRotation = Mathf.Clamp(xRotation, verticalRotationBounds.x, verticalRotationBounds.y);

    cameraArm.localRotation = Quaternion.Euler(xRotation, yRotation, 0);
  }

  private void OnDrawGizmos() {
    Gizmos.DrawWireCube(offset, bounds);
  }
}
