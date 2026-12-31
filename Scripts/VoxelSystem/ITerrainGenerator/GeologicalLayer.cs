namespace VoxelSystem;

public record struct GeologicalLayer(
    Voxel.VoxelTypeEnum VoxelType,
    int MaxDepth
);