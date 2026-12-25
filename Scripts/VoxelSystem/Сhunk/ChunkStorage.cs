using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ChunkStorage
{
	private readonly Dictionary<Vector2I, Dictionary<Vector3I, Chunk>> _chunkColumns = new();
	private readonly Dictionary<Vector3I, Chunk> _chunks = new();

	public void AddChunk(Vector3I coordinate, Chunk chunk)
	{
		if (!_chunkColumns.TryGetValue(new Vector2I(coordinate.X, coordinate.Z), out Dictionary<Vector3I, Chunk> chunks))
			throw new ArgumentException($"Столбец {new Vector2I(coordinate.X, coordinate.Z)} не найден.");
		
		if (chunks.ContainsKey(coordinate))
			throw new ArgumentException($"Чанк по координатам {coordinate} уже существует.");

		_chunks.Add(coordinate, chunk);
	}

	public void RemoveChunk(Vector3I coordinate)
	{
		if (!_chunkColumns.TryGetValue(new Vector2I(coordinate.X, coordinate.Z), out Dictionary<Vector3I, Chunk> chunks))
			throw new ArgumentException($"Столбец {new Vector2I(coordinate.X, coordinate.Z)} не найден.");
		
		if (!chunks.ContainsKey(coordinate))
			throw new ArgumentException($"Чанк по координатам {coordinate} не найден.");

		_chunks.Remove(coordinate);
	}

	public Chunk GetChunk(Vector3I coordinate)
	{
		if (!_chunkColumns.TryGetValue(new Vector2I(coordinate.X, coordinate.Z), out Dictionary<Vector3I, Chunk> chunks))
			throw new ArgumentException($"Столбец {new Vector2I(coordinate.X, coordinate.Z)} не найден.");
		
		if (!chunks.TryGetValue(coordinate, out Chunk chunk))
			throw new ArgumentException($"Чанк по координатам {coordinate} не найден.");

		return chunk;
	}

	public Dictionary<Vector3I, Chunk> GetChunkColumn(Vector3I coordinate)
	{
		if (!_chunkColumns.TryGetValue(new Vector2I(coordinate.X, coordinate.Z), out Dictionary<Vector3I, Chunk> chunks))
			throw new ArgumentException($"Столбец {new Vector2I(coordinate.X, coordinate.Z)} не найден.");

		return chunks;
	}


	/*
	public void AddChunk(Vector3I coordinate, Chunk chunk)
	{
		if (_chunks.ContainsKey(coordinate))
			throw new ArgumentException($"Чанк по координатам {coordinate} уже существует.");

		_chunks.Add(coordinate, chunk);
	}

	public void AddChunks(Dictionary<Vector3I, Chunk> chunks)
	{
		foreach ((Vector3I coordinate, Chunk chunk) in chunks)
		{
			if (_chunks.ContainsKey(coordinate))
				throw new ArgumentException($"Чанк по координатам {coordinate} уже существует.");

			_chunks.Add(coordinate, chunk);
		}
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
	*/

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

	public static int PosToCoord(float value)
	{
		return Mathf.FloorToInt(value / Chunk.SIZE);
	}
	public static Vector2I PosToCoord(Vector2 position)
	{
		return new Vector2I(PosToCoord(position.X),
							PosToCoord(position.Y));
	}
	public static Vector3I PosToCoord(Vector3 position)
	{
		return new Vector3I(PosToCoord(position.X),
							PosToCoord(position.Y),
							PosToCoord(position.Z));
	}

	public static int CoordToPos(int value)
	{
		return value * Chunk.SIZE;
	}
	public static Vector2I CoordToPos(Vector2I position)
	{
		return position * Chunk.SIZE;
	}
	public static Vector3I CoordToPos(Vector3I position)
	{
		return position * Chunk.SIZE;
	}
}
