using Godot;
using System;
using System.Collections.Generic;

public interface ITerrainGenerate
{
	void RandomizeNoiseSeed();
	Dictionary<Vector3I,Chunk> GenerateTerrainForChunks(Dictionary<Vector3I,Chunk> chunks);
}
