using System.Collections.Generic;
using VoxelSystem;
using Godot;
using System;

public class Column
{
    private readonly Dictionary<Vector3I, Chunk> _chunks = new();

	public static readonly Vector2I[] COLUMN_SIDES = {Vector2I.Right, Vector2I.Left, Vector2I.Up, Vector2I.Down};

	public void AddChunk(Vector3I coordinate, Chunk chunk)
	{
		if (_chunks.ContainsKey(coordinate))
			throw new ArgumentException($"Чанк по координатам {coordinate} в столбце уже существует.");
		
		_chunks.Add(coordinate, chunk);
	}

	public Chunk GetChunk(Vector3I coordinate)
	{
		if (!_chunks.TryGetValue(coordinate, out Chunk chunk))
		{
			chunk = new Chunk();
			chunk.ChangeFillType(Voxel.VoxelTypeEnum.Air);
		}
		
		return chunk;
	}

	public Dictionary<Vector3I, Chunk> GetAllChunks()
	{
		return _chunks;
	}

	public void RemoveChunk(Vector3I coordinate)
	{
		if (!_chunks.ContainsKey(coordinate))
			throw new ArgumentException($"Чанк по координатам {coordinate} в столбце не найден.");
		
		_chunks.Remove(coordinate);
	}
}