using System.Collections.Generic;
using Godot;
namespace VoxelWorldSystem;
public class CoodinateAndNeighborChunks
{
    public Vector3I Coordinate;
    public Dictionary<Vector3I,Chunk> NeighborChunks;

    public CoodinateAndNeighborChunks(Vector3I coordinate, Dictionary<Vector3I,Chunk> neighborChunks)
    {
        Coordinate = coordinate;
        NeighborChunks = neighborChunks;
    }
}