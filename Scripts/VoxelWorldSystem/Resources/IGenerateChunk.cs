using Godot;
namespace VoxelWorldSystem;
public interface IGenerateChunk
{
	Chunk GenerateChunk(Vector3I coordinate, ulong seed);
}
