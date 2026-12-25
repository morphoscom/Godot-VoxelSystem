using System.Collections.Generic;
using Godot;

namespace VoxelSystem;

public class ColumnCoordinate
{
    
    public List<Vector2I> StorageAdded { get; init; } = new();
    public List<Vector2I> StorageRemoved { get; init; } = new();

    public List<Vector2I> RenderAdded { get; init; } = new();
    public List<Vector2I> RenderRemoved { get; init; } = new();
}