using Godot;

namespace VoxelWorldSystem;
public partial class ChunkRenderer : StaticBody3D
{
    private static readonly StandardMaterial3D standardMaterial3D = new()
    {
        VertexColorUseAsAlbedo = true
    };

    public void AddMesh(ArrayMesh arrayMesh, Vector3I coordinate)
    {
        MeshInstance3D meshInstance3D = new();
        {
            meshInstance3D.Mesh = arrayMesh;
            meshInstance3D.MaterialOverride = standardMaterial3D;
            meshInstance3D.Position = ChunkStorage.ConvertToChunkPos(coordinate);
            meshInstance3D.Name = $"mesh_({coordinate.X},{coordinate.Y},{coordinate.Z})";
        }

        AddChild(meshInstance3D);
    }

    public void RemoveMesh(Vector3I coordinate)
    {
        MeshInstance3D meshInstance3D = GetNodeOrNull<MeshInstance3D>($"mesh_({coordinate.X},{coordinate.Y},{coordinate.Z})");
        if (meshInstance3D == null) 
            return;

        meshInstance3D.QueueFree();
    }

    public void UpdateMesh(ArrayMesh arrayMesh ,Vector3I coordinate)
    {
        MeshInstance3D meshInstance3D = GetNodeOrNull<MeshInstance3D>($"mesh_({coordinate.X},{coordinate.Y},{coordinate.Z})");
        if (meshInstance3D == null) 
            return;

        meshInstance3D.Mesh = arrayMesh;
    }
}
