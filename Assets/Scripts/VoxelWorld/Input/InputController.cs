using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : VoxelWorldComponent {
  [Header("Inputs")]
  [SerializeField] private InputAction mousePosition;
  [SerializeField] private InputAction placeAction;
  [SerializeField] private InputAction heightAction;
  [SerializeField] private InputAction pauseAction;

  public ComputeShader inputShader;
  private int inputKernelIndex;

  [SerializeField] private Camera cam;
  private Plane targetPlane;
  private int targetHeight;
  private int maxHeight;

  [SerializeField] private CreateSettings createSettings;

  [Header("Visuals")]
  [SerializeField] private Transform xLine;
  [SerializeField] private Transform zLine;

  private bool mouseWithinArea;
  private int3 voxelWorldPosition;
  private VoxelWorldConfigSO voxelWorldConfig;

  private void OnEnable() {
    mousePosition.Enable();
    placeAction.Enable();
    heightAction.Enable();
    pauseAction.Enable();
  }

  private void OnDisable() {
    mousePosition.Disable();
    placeAction.Disable();
    heightAction.Disable();
    pauseAction.Disable();
  }

  public override void init(VoxelWorldController vwController) {
    voxelWorldConfig = vwController.vwc;
    inputKernelIndex = inputShader.FindKernel("Input");
    inputShader.SetInt("_TargetIndex", 148 * 108 * 43);
    inputShader.SetInt("_VoxelType", 0);
    inputShader.SetInt("_Width", vwController.vwc.worldSize);
    inputShader.SetInt("_Depth", vwController.vwc.worldSize);
    inputShader.SetInt("_Height", vwController.vwc.worldSize);
    inputShader.SetBuffer(inputKernelIndex, "_VoxelWriteBuffer", vwController.GetVoxelWriteBuffer());
    maxHeight = vwController.vwc.worldSize;
    targetHeight = maxHeight - 1;
  }

  public override void simulate(VoxelWorldController vwController) {
    if (placeAction.ReadValue<float>() == 0.0f || pauseAction.ReadValue<float>() == 1.0f) {
      return;
    } else {
      if (!mouseWithinArea) return;
      inputShader.SetInt("_TargetIndex", vwController.vwc.GetIndexFromPosition(voxelWorldPosition));
      inputShader.SetInt("_CreationShape", createSettings.creationShape);
      inputShader.SetInt("_CreationScale", createSettings.creationSize);
      inputShader.SetInt("_CreationMethod", createSettings.creationMethod);
      SetSelectedMaterial();
    }
    inputShader.SetBuffer(inputKernelIndex, "_VoxelWriteBuffer", vwController.GetVoxelWriteBuffer());
    inputShader.SetBuffer(inputKernelIndex, "_VoxelReadBuffer", vwController.GetVoxelReadBuffer());
    int threadGroups = Mathf.CeilToInt(vwController.vwc.worldSize / 8.0f);
    inputShader.Dispatch(inputKernelIndex, threadGroups, threadGroups,threadGroups);
  }

  private (bool, int3) GetMouseVoxelWorldPosition(VoxelWorldConfigSO vwc) {
    int3 targetPosition = new int3(0);
    bool withinArea = true;
    targetPlane = new Plane(Vector3.up, Vector3.up * targetHeight / maxHeight);

    Ray mouseRay = cam.ScreenPointToRay(mousePosition.ReadValue<Vector2>());

    if (targetPlane.Raycast(mouseRay, out float distance)) {
      float3 worldPosition = mouseRay.GetPoint(distance);
      
      withinArea = worldPosition.x > -0.5f && worldPosition.x < 0.5f && worldPosition.z > -0.5f && worldPosition.z < 0.5f;
      
      worldPosition.x = math.clamp(worldPosition.x, -0.5f, 0.5f)+0.5f;
      worldPosition.z = math.clamp(worldPosition.z, -0.5f, 0.5f)+0.5f;

      targetPosition.x = (int)math.floor(worldPosition.x * (vwc.worldSize-1));
      targetPosition.z = (int)math.floor(worldPosition.z * (vwc.worldSize-1));
      targetPosition.y = targetHeight;
    }
    return (withinArea, targetPosition);
  }

  private void UpdateHeight() {
    if (heightAction.ReadValue<float>() == 0.0f) return;
    if (heightAction.ReadValue<float>() > 0.0f) {
      targetHeight = (targetHeight + 1) % maxHeight;
    } else {
      if (targetHeight == 0) targetHeight = maxHeight - 1;
      else targetHeight -= 1;
    }
  }

  private void FixedUpdate() {
    if (voxelWorldConfig == null) return;

    UpdateHeight();
    
    (mouseWithinArea, voxelWorldPosition) = GetMouseVoxelWorldPosition(voxelWorldConfig);
    
    if(voxelWorldPosition.y == 0) return;

    Vector3 height = Vector3.up * ((float)voxelWorldPosition.y / (float)(voxelWorldConfig.worldSize - 1));

    xLine.position = Vector3.right * ((float)voxelWorldPosition.x / (float)(voxelWorldConfig.worldSize - 1) - 0.5f) + height;
    zLine.position = Vector3.forward * ((float)voxelWorldPosition.z / (float)(voxelWorldConfig.worldSize - 1) - 0.5f) + height;
  }

  private void SetSelectedMaterial() {
    inputShader.SetInt("_Voxel", (int)VoxelProperties.ConstructVoxel((VoxelProperties.types)createSettings.creationType, (uint)UnityEngine.Random.Range(0,5)));
  }
}
