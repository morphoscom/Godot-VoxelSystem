using Godot;
public interface IGenerateChunk
{
	Chunk GenerateChunk(Vector3I coordinate, ulong seed);
}
