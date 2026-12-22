using Godot;

namespace VoxelSystem;

public interface ITerrainGenerator
{
	Chunk GenerateChunk(Vector3I coordinate);
}
