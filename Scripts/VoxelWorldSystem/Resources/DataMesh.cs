using Godot;
using System;
namespace VoxelWorldSystem;
public class DataMesh
{
    public Chunk Chunk;
    public ArrayMesh ArrayMesh; 

    public DataMesh(Chunk chunk, ArrayMesh arrayMesh)
    {
        Chunk = chunk;
        ArrayMesh = arrayMesh;
    }
}