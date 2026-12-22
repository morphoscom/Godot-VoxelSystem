using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class Chunk
{
	public const int SIZE = 16;
	public const int COUNT = SIZE * SIZE * SIZE; 
	public static readonly Vector3I[] CHUNK_SIDES = {Vector3I.Right,Vector3I.Left,Vector3I.Up,Vector3I.Down,Vector3I.Forward,Vector3I.Back};

	private readonly Dictionary<Vector3I,Voxel> _voxels = new();

	/*
	public Chunk()
	{
		for (int x = 0; x >= SIZE - 1; x++)
		{
			for (int y = 0; y >= SIZE - 1; y++)
			{
				for (int z = 0; z >= SIZE - 1; z++)
				{
					_voxels.Add(new Vector3I(x,y,z), new Voxel());
				}
			}
		}
	}
	*/
	public void AddVoxel(Vector3I coordinate, Voxel newVoxel)
	{
		if (_voxels.ContainsKey(coordinate))
			throw new KeyNotFoundException($"Воксель по координатам {coordinate} уже существует.");

		_voxels[coordinate] = newVoxel;
	}

	public Voxel GetVoxel(Vector3I coordinate)
	{
		if (!_voxels.TryGetValue(coordinate, out Voxel voxel))
			throw new KeyNotFoundException($"Воксель по координатам {coordinate} не найден.");

		return voxel;
	}

	public void SetVoxel(Vector3I coordinate, Voxel newVoxel)
	{
		if (!_voxels.ContainsKey(coordinate))
			throw new KeyNotFoundException($"Воксель по координатам {coordinate} не найден.");

		_voxels[coordinate] = newVoxel;
	}

	public static Vector3I CoordinateToPosition(Vector3I chunkCoordinate)
	{
		return chunkCoordinate * Chunk.SIZE;
	}
	public static Vector2I CoordinateToPosition(Vector2I chunkCoordinate)
	{
		return chunkCoordinate * Chunk.SIZE;
	}

	/* Возможно перенести в новый соответсвующий класс с методами инструментами
	public static Vector3I ConvertToVoxelPos(Vector3I chunkCoordinate, Vector3I voxelCoordinate)
	{
		return ChunkStorage.ConvertToChunkPos(chunkCoordinate) + voxelCoordinate;
	}
	*/
}
