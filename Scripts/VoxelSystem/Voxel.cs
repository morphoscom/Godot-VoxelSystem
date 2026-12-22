namespace VoxelSystem;
public struct Voxel
{
	public VoxelTypeEnum Type;
	public bool isSolid = false;

	public Voxel(VoxelTypeEnum voxelType)
	{
		Type = voxelType;
	}

	public enum VoxelTypeEnum
	{
		Air,
		Grass,
		Dirt,
		Stone
	}
}
