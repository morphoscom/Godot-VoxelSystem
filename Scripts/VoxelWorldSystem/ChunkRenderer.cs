using Godot;
using System.Collections.Generic;

public partial class ChunkRenderer : StaticBody3D
{
    private static readonly StandardMaterial3D standardMaterial3D = new()
    {
        VertexColorUseAsAlbedo = true
    };

    public void AddMeshe(ArrayMesh arrayMesh, Vector3I coordinate)
    {
        MeshInstance3D meshInstance3D = new();
        meshInstance3D.Mesh = arrayMesh;
        meshInstance3D.MaterialOverride = standardMaterial3D;

        Vector3I position = ChunkStorage.ConvertToChunkPos(coordinate);
        meshInstance3D.Position = position;

        meshInstance3D.Name = $"mesh({position.X},{position.Y},{position.Z})";

        AddChild(meshInstance3D);
    }

    public void RemoveMeshe(Vector3I coordinate)
    {
        Vector3I position = ChunkStorage.ConvertToChunkPos(coordinate);
        MeshInstance3D meshInstance3D = GetNodeOrNull<MeshInstance3D>($"mesh({position.X},{position.Y},{position.Z})");

        if (meshInstance3D == null) 
            return;

        meshInstance3D.QueueFree();
    }
}
