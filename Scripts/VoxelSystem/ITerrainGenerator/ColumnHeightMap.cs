using Godot;
using System.Collections.Generic;

namespace VoxelSystem;

public class ColumnHeightMap
{
    public int MaxValue {get; set;} = int.MinValue;
    public int MinValue {get; set;} = int.MaxValue;
    public Dictionary<Vector2I, int> Heights {get; set;} = new();
}