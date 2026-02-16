using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

public class VoxelWorldController : MonoBehaviour {
  [HideInInspector]
  public UnityEvent<VoxelWorldController> DataInitialised;

  public VoxelWorldConfigSO vwc;

  private ComputeBuffer voxelReadBuffer;
  private ComputeBuffer voxelWriteBuffer;
  private ComputeBuffer voxelStatsBuffer;

  // Singleton
  public static VoxelWorldController Instance;
  private void Awake() {
    if (Instance == null || Instance == this) {
      Instance = this;
      return;
    }
    Destroy(gameObject);
  }


  private void Start() {
    int stride = sizeof(uint);
    voxelReadBuffer = new ComputeBuffer(vwc.voxelCount, stride);
    voxelWriteBuffer = new ComputeBuffer(vwc.voxelCount, stride);
    voxelStatsBuffer = new ComputeBuffer(1, stride);

    NativeArray<uint> initialData = new NativeArray<uint>(vwc.voxelCount, Allocator.Temp);
    for (int i = 0; i < initialData.Length; i++) {
      initialData[i] = 0;
    }
    voxelReadBuffer.SetData(initialData);
    voxelWriteBuffer.SetData(initialData);

    DataInitialised.Invoke(this);
  }

  public ComputeBuffer GetVoxelReadBuffer() {
    return voxelReadBuffer;
  }

  public ComputeBuffer GetVoxelWriteBuffer() {
    return voxelWriteBuffer;
  }

  public ComputeBuffer GetVoxelStatsBuffer() {
    return voxelStatsBuffer;
  }

  public void SwapBuffers() {
    var temp = voxelReadBuffer;
    voxelReadBuffer = voxelWriteBuffer;
    voxelWriteBuffer = temp;
  }


  void OnDestroy() {
    if (voxelReadBuffer != null) voxelReadBuffer.Release();
    if (voxelWriteBuffer != null) voxelWriteBuffer.Release();
  }
}