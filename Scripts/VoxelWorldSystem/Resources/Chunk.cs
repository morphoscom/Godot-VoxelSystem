using Godot;
using System;

namespace VoxelWorldSystem;
public class Chunk
{
	public const byte SIZE = 16;
	public static readonly Vector3I[] CHUNK_FACES = {Vector3I.Right,Vector3I.Left,Vector3I.Up,Vector3I.Down,Vector3I.Forward,Vector3I.Back}; 
	private Voxel[] _voxels = new Voxel[SIZE * SIZE * SIZE];

	public Voxel GetVoxel(Vector3I coordinate)
	{
		return _voxels[CoordinateToIndex(coordinate)];
	}

	public void SetVoxel(Vector3I coordinate, VoxelTypeEnum voxelType)
	{
		Voxel voxel = new(voxelType);
		_voxels[CoordinateToIndex(coordinate)] = voxel;
	}

	// Возможно перенести в новый соответсвующий класс с методами инструментами
	public static Vector3I ConvertToVoxelPos(Vector3I chunkCoordinate, Vector3I voxelCoordinate)
	{
		return ChunkStorage.ConvertToChunkPos(chunkCoordinate) + voxelCoordinate;
	}

	private static int CoordinateToIndex(Vector3I coordinate)
	{
		if (coordinate.X < 0 || coordinate.X >= SIZE ||
			coordinate.Y < 0 || coordinate.Y >= SIZE ||
			coordinate.Z < 0 || coordinate.Z >= SIZE)
		{
			throw new ArgumentNullException(nameof(coordinate));
		}
		else
		{
			return coordinate.X + SIZE * (coordinate.Y + SIZE * coordinate.Z);
		}
	}
}
