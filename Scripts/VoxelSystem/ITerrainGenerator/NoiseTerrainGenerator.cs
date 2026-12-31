using System;
using System.Collections.Generic;
using Godot;

namespace VoxelSystem;

public class NoiseTerrainGenerator : ITerrainGenerator
{
	private readonly FastNoiseLite _fastNoiseLite = new();

	private readonly GeologicalLayer[] _geologicalLayers =
	{
		new(Voxel.VoxelTypeEnum.Air, -1),
    	new(Voxel.VoxelTypeEnum.Grass, 0),
    	new(Voxel.VoxelTypeEnum.Dirt, 4)
	};

	public NoiseTerrainGenerator(int seed)
	{
		_fastNoiseLite.Seed = seed;
	}

	public int Amplitude {get;} = 50;
	public int Offset {get;} = 50;
	public int MinHeight {get;} = 0;
	public int MaxHeight {get;} = 300;

	public Column GenerateColumn(Vector2I coordinate)
	{
		ColumnHeightMap heightMap = GetHeightMap(CoordUtils.CoordToPos(coordinate));
		
		Column column = new();

		//Заполнить столбец чанками и разделить поверхность от неба
		for (int chunkCoordY = CoordUtils.PosToCoord(MaxHeight); chunkCoordY >= CoordUtils.PosToCoord(MinHeight); chunkCoordY--)
		{
			Vector3I chunkCoord = new Vector3I(coordinate.X, chunkCoordY, coordinate.Y);
			Chunk chunk = new();

			if (chunkCoordY > CoordUtils.PosToCoord(heightMap.MaxValue))
			{
				chunk.ChangeFillType(Voxel.VoxelTypeEnum.Air);
			}
			else
			{
				chunk.ChangeFillType(Voxel.VoxelTypeEnum.Stone);
				DebugDraw3D.DrawBox(CoordUtils.CoordToPos(chunkCoord), Quaternion.Identity, new Vector3(16,16,16), Colors.Blue, false, 5f);
			}

			column.AddChunk(chunkCoord, chunk);

			
		}

		//Устанавливаем верхий геологический слой
		foreach ((Vector2I voxelCoordXZ, int noiseHeight) in heightMap.Heights)
		{
			int MaxHeight = CoordUtils.CoordToPos(CoordUtils.PosToCoord(heightMap.MaxValue)) + Chunk.SIZE - noiseHeight;
			int previousDepth = -MaxHeight;
			foreach (GeologicalLayer layer in _geologicalLayers)
			{
				for (int depth = previousDepth + 1; depth <= layer.MaxDepth; depth++)
				{
					int chunkCoordY = CoordUtils.PosToCoord(noiseHeight - depth);
					Vector3I chunkCoord = new Vector3I(coordinate.X, chunkCoordY, coordinate.Y);

					Chunk chunk = column.GetChunk(chunkCoord);

					int voxelCoordY = noiseHeight - depth - CoordUtils.CoordToPos(chunkCoordY);
					Vector3I voxelCoord = new Vector3I(voxelCoordXZ.X, voxelCoordY, voxelCoordXZ.Y);

					Voxel voxel = new Voxel(layer.VoxelType);

					chunk.AddVoxel(voxelCoord, voxel);
				}

				previousDepth = layer.MaxDepth;
			}
		}

		return column;
	}

	//Получить координаты высот, мин и макс высота поверхности
	private ColumnHeightMap GetHeightMap(Vector2I columnPos)
	{
		ColumnHeightMap heightMap = new();
		
		for (int voxelColumnX = 0; voxelColumnX <= Chunk.SIZE - 1; voxelColumnX++)
		{
			for (int voxelColumnZ = 0; voxelColumnZ <= Chunk.SIZE - 1; voxelColumnZ++)
			{
				Vector2I voxelColumnCoord = new Vector2I(voxelColumnX, voxelColumnZ);
				//Получаем Y колонны вокселя
				int noisePosY = GetVoxelYValue(columnPos + voxelColumnCoord);

				heightMap.Heights.Add(voxelColumnCoord, noisePosY);

				heightMap.MinValue = Math.Min(heightMap.MinValue, noisePosY);
				heightMap.MaxValue = Math.Max(heightMap.MaxValue, noisePosY);
			}
		}

		return heightMap;
	}

	private int GetVoxelYValue(Vector2I position)
	{
		return Mathf.FloorToInt(_fastNoiseLite.GetNoise2D(position.X, position.Y) * Amplitude + Offset); 
	}
}
