using Godot;
using System.Collections.Generic;

public partial class ChunkRenderer : StaticBody3D
{
    private static readonly StandardMaterial3D standardMaterial3D = new()
    {
        VertexColorUseAsAlbedo = true
    };

    public void AddMeshes(Dictionary<Vector3I,ArrayMesh> arrayMeshes)
    {
        foreach((Vector3I coordinate,ArrayMesh arrayMesh) in arrayMeshes)
        {
            standardMaterial3D.VertexColorUseAsAlbedo = true;

            MeshInstance3D meshInstance3D = new();
            meshInstance3D.Mesh = arrayMesh;
            meshInstance3D.MaterialOverride = standardMaterial3D;
            Vector3I position = ChunkStorage.ConvertToChunkPos(coordinate);
            meshInstance3D.Position = position;

            meshInstance3D.Name = $"mesh({position.X},{position.Y},{position.Z})";

            AddChild(meshInstance3D);
        }
    }

    public void RemoveMeshes(List<Vector3I> coordinates)
    {
        foreach(Vector3I coordinate in coordinates)
        {
            Vector3I position = ChunkStorage.ConvertToChunkPos(coordinate);
            MeshInstance3D meshInstance3D = GetNodeOrNull<MeshInstance3D>($"mesh({position.X},{position.Y},{position.Z})");

            if (meshInstance3D == null) 
                continue;

            meshInstance3D.Free();
        }
    }
}
