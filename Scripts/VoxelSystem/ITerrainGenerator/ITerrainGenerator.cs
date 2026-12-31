using System.Collections.Generic;
using Godot;

namespace VoxelSystem;

public interface ITerrainGenerator
{
	public int Amplitude {get;}
	public int Offset {get;}
	public Column GenerateColumn(Vector2I coordinate);
}
