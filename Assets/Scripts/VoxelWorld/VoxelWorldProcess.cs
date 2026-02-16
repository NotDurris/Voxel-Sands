using UnityEngine;

public class VoxelWorldProcess : MonoBehaviour {
  public VoxelWorldComponent[] voxelWorldComponents;

  private VoxelWorldController vwController;

  public void Start() {
    if (VoxelWorldController.Instance == null) {
      enabled = false;
      return;
    }
    vwController = VoxelWorldController.Instance;
  }

  public void Process() {
    foreach(VoxelWorldComponent vwComponent in voxelWorldComponents) {
      vwComponent.simulate(vwController);
    }
    vwController.SwapBuffers();
  }

  public void FixedUpdate() {
    Process();
  }
}
