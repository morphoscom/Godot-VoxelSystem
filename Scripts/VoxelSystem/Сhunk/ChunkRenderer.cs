using Godot;

namespace VoxelSystem;

public class ChunkRenderer
{
    private readonly StandardMaterial3D standardMaterial3D = new()
    {
        VertexColorUseAsAlbedo = true
    };
    
    private readonly Node _parent;

    public ChunkRenderer(Node parent)
    {
        _parent = parent;
    }

    public void AddMesh(Vector3I coordinate, ArrayMesh arrayMesh)
    {
        MeshInstance3D meshInstance3D = new();
        {
            meshInstance3D.Mesh = arrayMesh;
            meshInstance3D.MaterialOverride = standardMaterial3D;
            meshInstance3D.Position = ChunkStorage.CoordToPos(coordinate);
            meshInstance3D.Name = $"mesh_({coordinate.X},{coordinate.Y},{coordinate.Z})";
        }

        _parent.AddChild(meshInstance3D);
    }

    public void RemoveMesh(Vector3I coordinate)
    {
        MeshInstance3D meshInstance3D = _parent.GetNodeOrNull<MeshInstance3D>($"mesh_({coordinate.X},{coordinate.Y},{coordinate.Z})");
        if (meshInstance3D == null) 
            return;

        meshInstance3D.QueueFree();
    }

    public void UpdateMesh(ArrayMesh arrayMesh ,Vector3I coordinate)
    {
        MeshInstance3D meshInstance3D = _parent.GetNodeOrNull<MeshInstance3D>($"mesh_({coordinate.X},{coordinate.Y},{coordinate.Z})");
        if (meshInstance3D == null) 
            return;

        meshInstance3D.Mesh = arrayMesh;
    }
}
