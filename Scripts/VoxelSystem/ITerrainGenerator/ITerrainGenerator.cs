using System.Collections.Generic;
using Godot;

namespace VoxelSystem;

public interface ITerrainGenerator
{
	public int Amplitude {get;}
	public int Offset {get;}
	public int GetVoxelYValue(Vector2I position);
	Dictionary<Vector3I, Chunk> GenerateChunk(Vector2I coordinate);
}
