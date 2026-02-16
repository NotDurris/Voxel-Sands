using UnityEngine;

public abstract class VoxelWorldComponent : MonoBehaviour {
  [SerializeField] private VoxelWorldController vwController;
  private void Awake() {
    vwController.DataInitialised.AddListener(init);
  }

  public abstract void init(VoxelWorldController vwController);

  public abstract void simulate(VoxelWorldController vwController);
}
