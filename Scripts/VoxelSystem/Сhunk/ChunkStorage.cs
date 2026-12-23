using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ChunkStorage
{
	private readonly Dictionary<Vector3I, Chunk> _chunks = new();

	public void AddChunk(Vector3I coordinate, Chunk chunk)
	{
		if (_chunks.ContainsKey(coordinate))
			throw new ArgumentException($"Чанк по координатам {coordinate} уже существует.");

		_chunks.Add(coordinate, chunk);
	}

	public void RemoveChunk(Vector3I coordinate)
	{
		if(!_chunks.ContainsKey(coordinate))
			throw new KeyNotFoundException("Чанк по координатам {coordinate} не найден.");
		
		_chunks.Remove(coordinate);
	}

	public Chunk GetChunk(Vector3I coordinate)
	{
		if(!_chunks.TryGetValue(coordinate, out Chunk chunk))
			throw new KeyNotFoundException("Чанк по координатам {coordinate} не найден.");
		
		return chunk;
	}

	public Dictionary<Vector3I, Chunk> GetNeighborChunks(Vector3I coordinate)
	{
		Dictionary<Vector3I, Chunk> neighborChunks = new();

		if (!_chunks.ContainsKey(coordinate))
			throw new KeyNotFoundException("Чанк по координатам {coordinate} не найден.");

		foreach (Vector3I neighborSide in Chunk.CHUNK_SIDES)
		{
			if (!_chunks.TryGetValue(neighborSide + coordinate, out Chunk neighborChunk))
				continue;

			neighborChunks.Add(neighborSide + coordinate, neighborChunk);
		}

		return neighborChunks;
	}

	public static int PositionToCoordinate(float value)
	{
		return Mathf.FloorToInt(value / Chunk.SIZE);
	}
	public static Vector2I PositionToCoordinate(Vector2I position)
	{
		return new Vector2I(PositionToCoordinate(position.X),
							PositionToCoordinate(position.Y));
	}
	public static Vector3I PositionToCoordinate(Vector3I position)
	{
		return new Vector3I(PositionToCoordinate(position.X),
							PositionToCoordinate(position.Y),
							PositionToCoordinate(position.Z));
	}

	public static int CoordinateToPosition(int value)
	{
		return value * Chunk.SIZE;
	}
	public static Vector2I CoordinateToPosition(Vector2I position)
	{
		return new Vector2I(CoordinateToPosition(position.X),
							CoordinateToPosition(position.Y));
	}
	public static Vector3I CoordinateToPosition(Vector3I position)
	{
		return new Vector3I(CoordinateToPosition(position.X),
							CoordinateToPosition(position.Y),
							CoordinateToPosition(position.Z));
	}
}
