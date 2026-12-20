using Godot;
using System;
using System.Collections.Generic;

public class ChunkStorage
{
	private readonly Dictionary<Vector3I, Chunk> _chunks = new();

	// Возможно перенести в новый соответсвующий класс с методами инструментами
	public static Vector3I ConvertToChunkPos(Vector3I chunkCoordinate)
	{
		return chunkCoordinate * Chunk.SIZE;
	}

	public void AddChunk(Chunk chunk, Vector3I coordinate)
	{
		if (_chunks.ContainsKey(coordinate))
			return;

		_chunks.Add(coordinate,chunk);
	}

	public void RemoveChunk(Vector3I coordinate)
	{
		if(!_chunks.ContainsKey(coordinate))
			return;
		
		_chunks.Remove(coordinate);
	}

	public Chunk GetChunk(Vector3I coordinate)
	{
		_chunks.TryGetValue(coordinate, out Chunk chunk);

		return chunk;
	}
}
