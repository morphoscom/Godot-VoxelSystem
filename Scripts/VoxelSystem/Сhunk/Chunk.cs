using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class Chunk
{
	private readonly Dictionary<Vector3I,Voxel> _voxels = new();
	
	public Voxel.VoxelTypeEnum _fillVoxelType {get; private set;} = Voxel.VoxelTypeEnum.Air;

	public const int SIZE = 16;
	public const int COUNT = SIZE * SIZE * SIZE; 
	public static readonly Vector3I[] CHUNK_SIDES = {Vector3I.Right,Vector3I.Left,Vector3I.Up,Vector3I.Down,Vector3I.Forward,Vector3I.Back};
	
	public void AddVoxel(Vector3I coordinate, Voxel newVoxel)
	{
		if (_voxels.ContainsKey(coordinate))
			throw new KeyNotFoundException($"Воксель по координатам {coordinate} уже существует.");

		_voxels[coordinate] = newVoxel;
	}

	public Voxel GetVoxel(Vector3I coordinate)
	{
		if (!_voxels.TryGetValue(coordinate, out Voxel voxel))
			return new Voxel(_fillVoxelType);

		return voxel;
	}

	public void SetVoxel(Vector3I coordinate, Voxel newVoxel)
	{
		if (!_voxels.ContainsKey(coordinate))
			throw new KeyNotFoundException($"Воксель по координатам {coordinate} не найден.");

		_voxels[coordinate] = newVoxel;
	}

	public bool IsEmpty()
	{
		if (_voxels.Count == 0)
			return true;

		return false;
	}

	public void ChangeFillType(Voxel.VoxelTypeEnum fillVoxelType)
	{
		_fillVoxelType = fillVoxelType;
	}
}
