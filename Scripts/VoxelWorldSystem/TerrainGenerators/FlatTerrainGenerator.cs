using Godot;
namespace VoxelWorldSystem;
public partial class FlatTerrainGenerator : IGenerateChunk
{
	public Chunk GenerateChunk(Vector3I coordinate, ulong seed)
	{
		Chunk chunk = new();

		for (int x = 0; x < Chunk.SIZE;x++)
		{
			for (int y = 0; y < Chunk.SIZE;y++)
			{
				for (int z = 0; z < Chunk.SIZE;z++)
				{
					Vector3I voxelCoordinate = new Vector3I(x,y,z);
					Vector3I voxelPosition = Chunk.ConvertToVoxelPos(coordinate, voxelCoordinate); 

					int valueY = 10;

					int depth = valueY - voxelPosition.Y;

					if (depth < 0)
					{
						continue;
					}
					else if(depth == 0)
					{
						chunk.SetVoxel(voxelCoordinate,VoxelTypeEnum.Grass);
					}
					else if(depth <= 5)
					{
						chunk.SetVoxel(voxelCoordinate,VoxelTypeEnum.Dirt);
					}
					else if(depth > 5)
					{
						chunk.SetVoxel(voxelCoordinate,VoxelTypeEnum.Stone);
					}
				}
			}
		}
		
		return chunk;
	}
}
