using System;
using Godot;

namespace VoxelSystem;

public class NoiseTerrainGenerator : ITerrainGenerator
{
	private short _amplitude = 50;
	private short _offset = 50;
	private FastNoiseLite _fastNoiseLite = new();

	public NoiseTerrainGenerator(int seed)
	{
		_fastNoiseLite.Seed = seed;
	}

	public int GetVoxelYValue(int x, int z)
	{
		return Mathf.FloorToInt(_fastNoiseLite.GetNoise2D(x, z) * _amplitude + _offset); 
	}

	public Chunk GenerateChunk(Vector3I coordinate)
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

					int valueY = (int)(_fastNoiseLite.GetNoise2D(voxelPosition.X,voxelPosition.Z) * _amplitude + _offset);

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
