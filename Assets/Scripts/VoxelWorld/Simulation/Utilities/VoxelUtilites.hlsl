// This is an "include guard". It prevents the file from being included multiple times,
// which would cause function re-definition errors.
#ifndef VOXEL_UTILITIES_HLSL
#define VOXEL_UTILITIES_HLSL

#define TYPE_MASK 0xF
#define DENSITY_SHIFT 4
#define DENSITY_MASK 0xF
#define TIME_SHIFT 8
#define TIME_MASK 0xFF
#define RANDOM_SHIFT 16
#define RANDOM_MASK 0x3

// --- Packing and Unpacking Helper Functions ---
uint PackVoxel(uint type, uint density, uint time, uint random) {
  uint packedVoxel = type;
  
  packedVoxel |= density << DENSITY_SHIFT;
    
  packedVoxel |= time << TIME_SHIFT;
  
  packedVoxel |= random << RANDOM_SHIFT;
  
  return packedVoxel;
}

uint packValue(uint mask, uint shift, uint newValue, uint packedVoxel) {
  uint valueMask = mask << shift;
  valueMask = ~valueMask;
  packedVoxel &= valueMask;
  
  uint newBittedValue = (newValue & mask) << shift;
  packedVoxel |= newBittedValue;
  return packedVoxel;
}

uint UnpackType(uint packedVoxel)
{
  return packedVoxel & TYPE_MASK;
}

uint UnpackDensity(uint packedVoxel)
{
  return (packedVoxel >> DENSITY_SHIFT) & DENSITY_MASK;
}


uint UnpackTime(uint packedVoxel) {
  return (packedVoxel >> TIME_SHIFT) & TIME_MASK;
}

uint UnpackRandom(uint packedVoxel) {
  return (packedVoxel >> RANDOM_SHIFT) & RANDOM_MASK;
}

#endif 