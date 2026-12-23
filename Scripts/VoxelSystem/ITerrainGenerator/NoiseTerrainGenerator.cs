using System;
using System.Collections.Generic;
using Godot;

namespace VoxelSystem;

public class NoiseTerrainGenerator : ITerrainGenerator
{
	private FastNoiseLite _fastNoiseLite = new();

	public NoiseTerrainGenerator(int seed)
	{
		_fastNoiseLite.Seed = seed;
	}

	public int Amplitude {get;} = 50;
	public int Offset {get;} = 50;

	public int GetVoxelYValue(Vector2I position)
	{
		return Mathf.FloorToInt(_fastNoiseLite.GetNoise2D(position.X, position.Y) * Amplitude + Offset); 
	}

	public Dictionary<Vector3I,Chunk> GenerateChunk(Vector2I columnCoord)
	{
		Vector2I columnPos = ChunkStorage.CoordinateToPosition(columnCoord);

		Dictionary<Vector3I, Chunk> newChunks = new();

		// Здесь получаем координаты высот, мин и макс высота на чанк
		for (int voxelColumnX = 0; voxelColumnX <= Chunk.SIZE - 1; voxelColumnX++)
		{
			for (int voxelColumnZ = 0; voxelColumnZ <= Chunk.SIZE - 1; voxelColumnZ++)
			{
				
				Vector2I voxelColumnCoord = new Vector2I(voxelColumnX,voxelColumnZ);
				//Получаем Y колонны вокселя
				int noisePosY = GetVoxelYValue(columnPos + voxelColumnCoord);

				int chunkCoordY = ChunkStorage.PositionToCoordinate(noisePosY);
				Vector3I chunkCoord = new Vector3I(columnCoord.X,chunkCoordY,columnCoord.Y);
				if (!newChunks.TryGetValue(chunkCoord, out Chunk chunk))
					chunk = new Chunk();
					newChunks[chunkCoord] = chunk;

				for (int voxelCoordY = 0; voxelCoordY <= Chunk.SIZE - 1; voxelCoordY++)
				{
					Vector3I voxelCoord = new Vector3I(voxelColumnX, voxelCoordY, voxelColumnZ);
					int voxelPosY = ChunkStorage.CoordinateToPosition(chunkCoordY) + voxelCoordY;
					int depth = noisePosY - voxelPosY;

					if (depth < 0)
					{
						continue;
					}
					else if(depth == 0)
					{
						chunk.SetVoxel(voxelCoord, new Voxel(Voxel.VoxelTypeEnum.Grass));
						DebugDraw3D.DrawBox(ChunkStorage.CoordinateToPosition(chunkCoord) + voxelCoord,
											Quaternion.Identity, new Vector3(1,1,1), Colors.Green, false, 5f);
					}
					else if(depth <= 5)
					{
						chunk.SetVoxel(voxelCoord, new Voxel(Voxel.VoxelTypeEnum.Dirt));
						DebugDraw3D.DrawBox(ChunkStorage.CoordinateToPosition(chunkCoord) + voxelCoord,
											Quaternion.Identity, new Vector3(1,1,1), Colors.Brown, false, 5f);
					}
					else if(depth > 5)
					{
						chunk.SetVoxel(voxelCoord, new Voxel(Voxel.VoxelTypeEnum.Stone));
						DebugDraw3D.DrawBox(ChunkStorage.CoordinateToPosition(chunkCoord) + voxelCoord,
											Quaternion.Identity, new Vector3(1,1,1), Colors.Gray, false, 5f);
					}
				}
			}	
		}	

		return newChunks;
	}
}
