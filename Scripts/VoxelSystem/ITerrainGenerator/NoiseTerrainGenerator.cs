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

		int minVoxelPosY = int.MaxValue;
		int maxVoxelPosY = int.MinValue;

		Dictionary<Vector2I, int> heightCoords = new();

		// Здесь получаем координаты высот, мин и макс высота на чанк
		for (int voxelColumnX = 0; voxelColumnX <= Chunk.SIZE - 1; voxelColumnX++)
		{
			for (int voxelColumnZ = 0; voxelColumnZ <= Chunk.SIZE - 1; voxelColumnZ++)
			{
				Vector2I voxelColumnCoord = new Vector2I(voxelColumnX,voxelColumnZ);
				Vector2I voxelColumnPos = ChunkStorage.CoordinateToPosition(new Vector2I(voxelColumnX,voxelColumnZ));

				int voxelPosY = GetVoxelYValue(columnPos + voxelColumnPos);

				heightCoords.Add(voxelColumnCoord, voxelPosY);
			
				minVoxelPosY = Math.Min(minVoxelPosY, voxelPosY);
				maxVoxelPosY = Math.Max(maxVoxelPosY, voxelPosY);
			}
		}

		Dictionary<Vector3I, Chunk> newChunks = new();
		
		foreach ((Vector2I voxelColumnCoord, int voxelPosY) in heightCoords)
		{
			int voxelCoordY = voxelPosY - ChunkStorage.CoordinateToPosition(ChunkStorage.PositionToCoordinate(voxelPosY));
			Vector3I voxelCoord = new Vector3I(voxelColumnCoord.X, voxelCoordY, voxelColumnCoord.Y);

			Vector3I chunkCoord = ChunkStorage.PositionToCoordinate(voxelCoord);

			if (!newChunks.TryGetValue(chunkCoord, out Chunk chunk))
			{
				Chunk newChunk = new Chunk();
				newChunk.AddVoxel(voxelCoord, new Voxel());
				newChunks[chunkCoord] = new Chunk();

				continue;
			}

			chunk.AddVoxel(voxelCoord,new Voxel());
		}

		return newChunks;

		/*
		//Проходимся по столбу чанков
		for (int ChunkCoordY = ChunkStorage.PositionToCoordinate(maxVoxelPosY);
					ChunkCoordY >= ChunkStorage.PositionToCoordinate(minVoxelPosY);
					ChunkCoordY--)
		{
			Vector3I chunkCoordinate = new(columnCoord.X, ChunkCoordY, columnCoord.Y);
			Chunk newChunk = new Chunk();

			for(int voxelCoordX = 0; voxelCoordX <= Chunk.SIZE - 1; voxelCoordX++)
			{
				for(int voxelCoordZ = 0; voxelCoordZ <= Chunk.SIZE - 1; voxelCoordZ++)
				{
					if(!heightCoords.TryGetValue(new Vector2I(voxelCoordX, voxelCoordX), out int voxelPosY))
						throw new KeyNotFoundException($"Высота под координатой {new Vector2I(voxelCoordX, voxelCoordZ)} не найдена.");

					if (voxelPosY < ChunkStorage.CoordinateToPosition(chunkCoordinate.Y) ||
						voxelPosY > ChunkStorage.CoordinateToPosition(chunkCoordinate.Y) + Chunk.SIZE)
						continue;

					int voxelCoordY = voxelPosY - ChunkStorage.CoordinateToPosition(chunkCoordinate.Y);
					newChunk.AddVoxel(new Vector3I(x, voxelCoordY, z), new Voxel());

					DebugDraw3D.DrawBox(new Vector3I(x,voxelCoordY,z) + ChunkStorage.CoordinateToPosition(chunkCoordinate),Quaternion.Identity,
						new Vector3(1, 1, 1), Colors.Green, false, 15.0F);
				}
			} 

			GD.Print($"{maxVoxelPosY} макс высота вокселя");
			GD.Print($"{minVoxelPosY} мин высота вокселя");
			GD.Print($"{ChunkCoordY} высота чанка");
			DebugDraw3D.DrawBox(ChunkStorage.CoordinateToPosition(new Vector3I(chunkCoordX,ChunkCoordY,chunkCoordZ)),Quaternion.Identity,
				new Vector3(16, 16, 16), Colors.Green, false, 15.0F);

			//newChunks.Add(chunkCoordinate, newChunk);
		}
		*/
	}
	/*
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
	*/
}
