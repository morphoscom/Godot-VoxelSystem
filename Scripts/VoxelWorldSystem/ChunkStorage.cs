using Godot;
using System.Collections.Generic;

namespace VoxelWorldSystem;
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

	public Dictionary<Vector3I, Chunk> GetNeighborChunks(Vector3I originCoordinate)
	{
		Dictionary<Vector3I, Chunk> neighborChunks = new();

		if (!_chunks.TryGetValue(originCoordinate, out Chunk chunk))
			return neighborChunks;

		foreach (Vector3I chunkFace in Chunk.CHUNK_FACES)
		{
			if (!_chunks.TryGetValue(originCoordinate + chunkFace, out Chunk neighborChunk))
				continue;

			neighborChunks.Add(originCoordinate + chunkFace, neighborChunk);
		}

		return neighborChunks;
	}
}
