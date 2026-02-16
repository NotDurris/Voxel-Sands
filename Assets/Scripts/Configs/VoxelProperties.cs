using UnityEngine;

public struct Voxel {
  public uint type;
  public uint density;
}

public static class VoxelProperties {
  public enum types { Empty, Wood, Sand, Water, Fire, Steam }

  public static uint[] densities = {
    0,
    15,
    3,
    2,
    4,
    1
  };

  public static uint[] time = {
    0,
    0,
    0,
    0,
    64,
    128,
  };


  public static uint ConstructVoxel(types type, uint rand_int) {
    return (rand_int << 16) | (time[(uint)type] << 8) | (densities[(uint)type] << 4) | (uint)type;
  }
}
