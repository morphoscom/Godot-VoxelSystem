using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ChunkStorage
{
	private readonly Dictionary<Vector2I, Dictionary<Vector3I, Chunk>> _chunkColumns = new();

	public void AddChunk(Vector3I coordinate, Chunk chunk)
	{
		Vector2I columnCoordinate = new Vector2I(coordinate.X, coordinate.Z);

		if (!_chunkColumns.TryGetValue(columnCoordinate, out Dictionary<Vector3I, Chunk> chunks))
			chunks = new();
			_chunkColumns[columnCoordinate] = chunks;
		
		if (chunks.ContainsKey(coordinate))
			throw new ArgumentException($"Чанк по координатам {coordinate} уже существует.");

		chunks.Add(coordinate, chunk);
	}

	public void RemoveChunk(Vector3I coordinate)
	{
		if (!_chunkColumns.TryGetValue(new Vector2I(coordinate.X, coordinate.Z), out Dictionary<Vector3I, Chunk> chunks))
			throw new ArgumentException($"Столбец {new Vector2I(coordinate.X, coordinate.Z)} не найден.");
		
		if (!chunks.ContainsKey(coordinate))
			throw new ArgumentException($"Чанк по координатам {coordinate} не найден.");

		chunks.Remove(coordinate);
	}
	public void RemoveColumnChunks(Vector2I coordinate)
	{
		if (!_chunkColumns.ContainsKey(coordinate))
			throw new ArgumentException($"Столбец {coordinate} не найден.");

		_chunkColumns.Remove(coordinate);
	}

	public Chunk GetChunk(Vector3I coordinate)
	{
		if (!_chunkColumns.TryGetValue(new Vector2I(coordinate.X, coordinate.Z), out Dictionary<Vector3I, Chunk> chunks))
			throw new ArgumentException($"Столбец {new Vector2I(coordinate.X, coordinate.Z)} не найден.");
		
		if (!chunks.TryGetValue(coordinate, out Chunk chunk))
			throw new ArgumentException($"Чанк по координатам {coordinate} не найден.");

		return chunk;
	}

	public Dictionary<Vector3I, Chunk> GetColumnChunks(Vector2I coordinate)
	{
		if (!_chunkColumns.TryGetValue(coordinate, out Dictionary<Vector3I, Chunk> chunks))
			throw new ArgumentException($"Столбец по координатам {coordinate} не найден.");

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
		Vector2I coordinateXZ = new Vector2I(coordinate.X, coordinate.Z);
		
		Dictionary<Vector3I, Chunk> neighborChunks = new();

		foreach (Vector3I neighborSide in Chunk.CHUNK_SIDES)
		{
			Vector2I neighborSideXZ = new Vector2I(neighborSide.X, neighborSide.Z);

			if (neighborSide == Vector3I.Up || neighborSide == Vector3I.Down)
			{
				if (!_chunkColumns.TryGetValue(coordinateXZ, out Dictionary<Vector3I, Chunk> verticalChunks))
					throw new KeyNotFoundException($"Столбец по координатам {new Vector2I(coordinate.X, coordinate.Z)} не найден.");

				if (!verticalChunks.TryGetValue(coordinate + neighborSide, out Chunk verticalChunk))
					continue;

				neighborChunks.Add(coordinate + neighborSide, verticalChunk);
			}
			else
			{
				if (!_chunkColumns.TryGetValue(coordinateXZ + neighborSideXZ, out Dictionary<Vector3I, Chunk> horizontalChunks))
					throw new KeyNotFoundException($"Столбец по координатам {new Vector2I(coordinate.X, coordinate.Z)} не найден.");

				if (!horizontalChunks.TryGetValue(coordinate + neighborSide, out Chunk horizontalChunk))
					continue;

				neighborChunks.Add(coordinate + neighborSide, horizontalChunk);
			}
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
