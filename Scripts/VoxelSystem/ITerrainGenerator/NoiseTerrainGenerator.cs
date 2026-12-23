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
		Vector2I columnPos = ChunkStorage.CoordToPos(columnCoord);

		int minVoxelPosY = int.MaxValue;
		int maxVoxelPosY = int.MinValue;
		Dictionary<Vector2I, int> heightCoords = new();
		//Получить координаты высот, мин и макс высота поверхности
		for (int voxelColumnX = 0; voxelColumnX <= Chunk.SIZE - 1; voxelColumnX++)
		{
			for (int voxelColumnZ = 0; voxelColumnZ <= Chunk.SIZE - 1; voxelColumnZ++)
			{
				
				Vector2I voxelColumnCoord = new Vector2I(voxelColumnX, voxelColumnZ);
				//Получаем Y колонны вокселя
				int noisePosY = GetVoxelYValue(columnPos + voxelColumnCoord);

				heightCoords.Add(columnPos + voxelColumnCoord, noisePosY);
						
				minVoxelPosY = Math.Min(minVoxelPosY, noisePosY);
				maxVoxelPosY = Math.Max(maxVoxelPosY, noisePosY);
			}
		}

		//Заполнить словарь чанками 
		Dictionary<Vector3I, Chunk> chunks = new();
		for (int chunkCoordY = ChunkStorage.PosToCoord(minVoxelPosY); chunkCoordY <= ChunkStorage.PosToCoord(maxVoxelPosY); chunkCoordY++)
			chunks.Add(new Vector3I(columnCoord.X, chunkCoordY, columnCoord.Y), new Chunk());


		for (int voxelColumnX = 0; voxelColumnX <= Chunk.SIZE - 1; voxelColumnX++)
		{
			for (int voxelColumnZ = 0; voxelColumnZ <= Chunk.SIZE - 1; voxelColumnZ++)
			{
				Vector2I voxelColumnCoord = new Vector2I(voxelColumnX, voxelColumnZ);
			 	int	noisePosY = heightCoords[columnPos + voxelColumnCoord];

				foreach ((Vector3I chunkCoord, Chunk chunk) in chunks)
				{
					Vector3I chunkPos = ChunkStorage.CoordToPos(chunkCoord);

					for (int voxelCoordY = 0; voxelCoordY <= Chunk.SIZE - 1; voxelCoordY++)
					{
						Vector3I voxelCoord = new Vector3I(voxelColumnX, voxelCoordY, voxelColumnZ);
						int voxelPosY = chunkPos.Y + voxelCoordY;

						int height = voxelPosY - noisePosY; 

						if (height > 0)
						{
							continue;
						}
						else if(height == 0)
						{
							chunk.SetVoxel(voxelCoord, new Voxel(Voxel.VoxelTypeEnum.Grass));
							DebugDraw3D.DrawBox(ChunkStorage.CoordToPos(chunkCoord) + voxelCoord,
												Quaternion.Identity, new Vector3(1,1,1), Colors.Green, false, 5f);
						}
						else if(height >= -5)
						{
							chunk.SetVoxel(voxelCoord, new Voxel(Voxel.VoxelTypeEnum.Dirt));
							DebugDraw3D.DrawBox(ChunkStorage.CoordToPos(chunkCoord) + voxelCoord,
												Quaternion.Identity, new Vector3(1,1,1), Colors.Brown, false, 5f);
						}
						else if(height < -5)
						{
							chunk.SetVoxel(voxelCoord, new Voxel(Voxel.VoxelTypeEnum.Stone));
							DebugDraw3D.DrawBox(ChunkStorage.CoordToPos(chunkCoord) + voxelCoord,
												Quaternion.Identity, new Vector3(1,1,1), Colors.Gray, false, 5f);
						}
					}
				}
			}
		}	

		return chunks;
	}
}
