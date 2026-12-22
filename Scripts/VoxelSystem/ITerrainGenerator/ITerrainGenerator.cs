using Godot;

namespace VoxelSystem;

public interface ITerrainGenerator
{
	public int Amplitude {get;}
	public int Offset {get;}
	public int GetVoxelYValue(Vector2I position);
	Chunk GenerateChunk(Vector3I coordinate);
}
