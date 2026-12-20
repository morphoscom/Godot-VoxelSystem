using Godot;
using System;
using System.Collections.Generic;

public interface IGenerateChunk
{
	Chunk GenerateChunk(Vector3I coordinate, ulong seed);
}
