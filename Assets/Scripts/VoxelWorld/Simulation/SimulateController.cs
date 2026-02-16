using Unity.Collections;
using UnityEngine;

public class SimulateController : VoxelWorldComponent {
  public ComputeShader simulationShader;

  private int simulationKernelIndex;
  private int clearKernelIndex;

  public override void init(VoxelWorldController vwController) {
    simulationShader.SetInt("_Width", vwController.vwc.worldSize);
    simulationShader.SetInt("_Height", vwController.vwc.worldSize);
    simulationShader.SetInt("_Depth", vwController.vwc.worldSize);

    simulationKernelIndex = simulationShader.FindKernel("Simulate");
    clearKernelIndex = simulationShader.FindKernel("ClearBuffer");
    
    simulationShader.SetBuffer(simulationKernelIndex, "_VoxelReadBuffer", vwController.GetVoxelReadBuffer());
    simulationShader.SetBuffer(simulationKernelIndex, "_VoxelWriteBuffer", vwController.GetVoxelWriteBuffer());
    simulationShader.SetBuffer(simulationKernelIndex, "_VoxelStatsBuffer", vwController.GetVoxelStatsBuffer());
  }

  public override void simulate(VoxelWorldController vwController) {
    int threadGroups = Mathf.CeilToInt(vwController.vwc.worldSize / 8.0f);
    
    //// We must link the WriteBuffer to the ClearKernel so it knows what to wipe.
    simulationShader.SetBuffer(clearKernelIndex, "_VoxelWriteBuffer", vwController.GetVoxelWriteBuffer());
        
    //// Dispatch the Clear Kernel
    simulationShader.Dispatch(clearKernelIndex, threadGroups, threadGroups, threadGroups);
    
    
    
    simulationShader.SetBuffer(simulationKernelIndex, "_VoxelReadBuffer", vwController.GetVoxelReadBuffer());
    simulationShader.SetBuffer(simulationKernelIndex, "_VoxelWriteBuffer", vwController.GetVoxelWriteBuffer());

    vwController.GetVoxelStatsBuffer().SetData(new NativeArray<uint>(1, Allocator.Temp));

    simulationShader.Dispatch(simulationKernelIndex, threadGroups, threadGroups, threadGroups);
  }
}
