using UnityEngine;

public class VisualController : VoxelWorldComponent {
  public Renderer boundsCubeRenderer;
  public Shader graphicsShader;

  private Material graphicsMaterial;

  public override void init(VoxelWorldController vwController) {
    // Create the material from the graphics shader
    graphicsMaterial = new Material(graphicsShader);

    // Set Material Bounds
    Bounds bounds = boundsCubeRenderer.bounds;
    graphicsMaterial.SetVector("_BoundsMin", bounds.min);
    graphicsMaterial.SetVector("_BoundsMax", bounds.max);

    boundsCubeRenderer.sharedMaterial = graphicsMaterial;

    graphicsMaterial.SetInt("_voxelWorldSize", vwController.vwc.worldSize);

    graphicsMaterial.SetBuffer("_VoxelData", vwController.GetVoxelReadBuffer());
  }

  public override void simulate(VoxelWorldController vwController) {
    graphicsMaterial.SetBuffer("_VoxelData", vwController.GetVoxelReadBuffer());
  }
}
