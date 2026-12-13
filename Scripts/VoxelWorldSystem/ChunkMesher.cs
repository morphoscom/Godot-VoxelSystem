using Godot;
using System;
using System.Collections.Generic;

public static class ChunkMesher
{
    private static readonly Face[] _faces =
    {
        // Right (+X)
        new(
            new Vector3I(1, 0, 0),
            new Vector3(1, 0, 0),
            new Vector3(1, 1, 0),
            new Vector3(1, 1, 1),
            new Vector3(1, 0, 1),
            Vector3.Right
        ),

        // Left (-X)
        new(
            new Vector3I(-1, 0, 0),
            new Vector3(0, 0, 1),
            new Vector3(0, 1, 1),
            new Vector3(0, 1, 0),
            new Vector3(0, 0, 0),
            Vector3.Left
        ),

        // Top (+Y)
        new(
            new Vector3I(0, 1, 0),
            new Vector3(0, 1, 0),
            new Vector3(0, 1, 1),
            new Vector3(1, 1, 1),
            new Vector3(1, 1, 0),
            Vector3.Up
        ),

        // Bottom (-Y)
        new(
            new Vector3I(0, -1, 0),
            new Vector3(0, 0, 1),
            new Vector3(0, 0, 0),
            new Vector3(1, 0, 0),
            new Vector3(1, 0, 1),
            Vector3.Down
        ),

        // Front (+Z)
        new(
            new Vector3I(0, 0, 1),
            new Vector3(1, 0, 1),
            new Vector3(1, 1, 1),
            new Vector3(0, 1, 1),
            new Vector3(0, 0, 1),
            Vector3.Back
        ),

        // Back (-Z)
        new(
            new Vector3I(0, 0, -1),
            new Vector3(0, 0, 0),
            new Vector3(0, 1, 0),
            new Vector3(1, 1, 0),
            new Vector3(1, 0, 0),
            Vector3.Forward
        )
    };

    // TODO:    Сместить координаты на (0,0,0) для экономии памяти на больших растояниях
    //          Также распелить на методы
    public static Dictionary<Vector3I,ArrayMesh> BuildMeshes(Dictionary<Vector3I,(Chunk originChunk, Dictionary<Vector3I,Chunk> neighborChunks)> chunks)
    {
        Dictionary<Vector3I,ArrayMesh> arrayMeshes = new();

        foreach ((Vector3I coordinate, (Chunk originChunk, Dictionary<Vector3I,Chunk> neighborChunks) data) in chunks)
        {
            ArgumentNullException.ThrowIfNull(data.originChunk);

            SurfaceTool surface = new();
            surface.Begin(Mesh.PrimitiveType.Triangles);

            bool hasGeometry = false;

            for(int x = 0; x < Chunk.SIZE; x++)
            {
                for(int y = 0; y < Chunk.SIZE; y++)
                {
                    for(int z = 0; z < Chunk.SIZE; z++)
                    {
                        Vector3I voxelCoordinate = new(x,y,z);

                        Voxel voxel = data.originChunk.GetVoxel(voxelCoordinate);

                        if (voxel.Type == VoxelTypeEnum.Air)
                            continue;

                        foreach(Face face in _faces)
                        {
                            Vector3I neighborVoxelCoordinate = voxelCoordinate + face.Direction; 

                            Voxel neighborVoxel;

                            if (neighborVoxelCoordinate.X < 0 || neighborVoxelCoordinate.X >= Chunk.SIZE ||
                                neighborVoxelCoordinate.Y < 0 || neighborVoxelCoordinate.Y >= Chunk.SIZE ||
                                neighborVoxelCoordinate.Z < 0 || neighborVoxelCoordinate.Z >= Chunk.SIZE)
                            {
                                Vector3I neighborChunkCoordinate = coordinate + face.Direction;
                                Vector3I neighborChunkPosition = ChunkStorage.ConvertToChunkPos(neighborChunkCoordinate);

                                Vector3I voxelPosition = Chunk.ConvertToVoxelPos(coordinate,voxelCoordinate);
                                Vector3I neighborVoxelPosition = voxelPosition + face.Direction;

                                neighborVoxelCoordinate = new Vector3I(neighborVoxelPosition.X - neighborChunkPosition.X,
                                                                        neighborVoxelPosition.Y - neighborChunkPosition.Y,
                                                                        neighborVoxelPosition.Z - neighborChunkPosition.Z);

                                if (data.neighborChunks.TryGetValue(neighborChunkCoordinate, out Chunk neighborChunk))
                                {
                                    neighborVoxel = neighborChunk.GetVoxel(neighborVoxelCoordinate);
                                }
                                else
                                {
                                    neighborVoxel = new Voxel();       
                                }
                            }
                            else
                            {
                                neighborVoxel = data.originChunk.GetVoxel(neighborVoxelCoordinate);
                            }

                            if(neighborVoxel.Type != VoxelTypeEnum.Air)
                                continue;

                            Color color = GetFaceColor(voxel.Type, face.Normal);

                            AddFace(surface, new Vector3(x,y,z), face, color);

                            hasGeometry = true;
                        }
                    }
                }
            }
            // пропускаем меш если он полностью пустой, например внутри других чанков
            if (!hasGeometry)
                continue;
        
            arrayMeshes.Add(coordinate,surface.Commit());
        }

        return arrayMeshes;
    }
    
    private static void AddFace(SurfaceTool surface, Vector3 origin, Face face, Color color)
    {
        // First triangle
        AddVertex(surface, origin + face.A, face.Normal, color);
        AddVertex(surface, origin + face.C, face.Normal, color);
        AddVertex(surface, origin + face.B, face.Normal, color);

        // Second triangle
        AddVertex(surface, origin + face.A, face.Normal, color);
        AddVertex(surface, origin + face.D, face.Normal, color);
        AddVertex(surface, origin + face.C, face.Normal, color);

    }

    private static void AddVertex(SurfaceTool surface, Vector3 position, Vector3 normal, Color color)
    {
        surface.SetNormal(normal);
        surface.SetColor(color);
        surface.AddVertex(position);
    }

    public static Color GetFaceColor(VoxelTypeEnum type, Vector3 normal)
    {
        return type switch
        {
            VoxelTypeEnum.Grass when normal == Vector3.Up =>
                new Color(0.25f, 0.65f, 0.18f),

            VoxelTypeEnum.Grass =>
                new Color(0.40f, 0.29f, 0.17f),

            VoxelTypeEnum.Dirt =>
                new Color(0.45f, 0.27f, 0.13f),

            VoxelTypeEnum.Stone =>
                new Color(0.48f, 0.48f, 0.50f),

            _ => Colors.Magenta
        };
    }	
}
