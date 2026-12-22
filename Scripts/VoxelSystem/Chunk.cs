using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class Chunk
{
	public const byte SIZE = 16;
	public static readonly Vector3I[] CHUNK_SIDES = {Vector3I.Right,Vector3I.Left,Vector3I.Up,Vector3I.Down,Vector3I.Forward,Vector3I.Back}; 
	private readonly Dictionary<Vector3I,Voxel> _voxels = new();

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

	/* Возможно перенести в новый соответсвующий класс с методами инструментами
	public static Vector3I ConvertToVoxelPos(Vector3I chunkCoordinate, Vector3I voxelCoordinate)
	{
		return ChunkStorage.ConvertToChunkPos(chunkCoordinate) + voxelCoordinate;
	}
	*/
}
