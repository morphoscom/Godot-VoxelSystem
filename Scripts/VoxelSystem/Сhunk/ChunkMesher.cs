using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public static class ChunkMesher
{
    public struct Face
    {
        public Vector3I Direction {get;}
        public Vector3 A {get;}
        public Vector3 B {get;}
        public Vector3 C {get;}
        public Vector3 D {get;}
        public Vector3 Normal {get;}

        public Face(Vector3I direction, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
        {
            Direction = direction;
            A = a;
            B = b;
            C = c;
            D = d;
            Normal = normal;
        }
    }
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

    public static ArrayMesh BuildMesh(Vector3I coordinate, Chunk chunk, Dictionary<Vector3I,Chunk> neighborChunks)
    {
        ArgumentNullException.ThrowIfNull(chunk);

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
                    Vector3I voxelPosition = ChunkStorage.CoordToPos(coordinate) + voxelCoordinate;

                    Voxel voxel = chunk.GetVoxel(voxelCoordinate);

                    if (voxel.Type == Voxel.VoxelTypeEnum.Air)
                        continue;

                    foreach(Face face in _faces)
                    {
                        Voxel neighborVoxel;

                        Vector3I neighborVoxelCoordinate = voxelCoordinate + face.Direction; 

                        if (neighborVoxelCoordinate.X < 0 || neighborVoxelCoordinate.X >= Chunk.SIZE ||
                            neighborVoxelCoordinate.Y < 0 || neighborVoxelCoordinate.Y >= Chunk.SIZE ||
                            neighborVoxelCoordinate.Z < 0 || neighborVoxelCoordinate.Z >= Chunk.SIZE)
                        {
                            Vector3I neighborChunkCoordinate = coordinate + face.Direction;
                            Vector3I neighborChunkPosition = ChunkStorage.CoordToPos(neighborChunkCoordinate);

                            Vector3I neighborVoxelPosition = voxelPosition + face.Direction;

                            neighborVoxelCoordinate = neighborChunkPosition - neighborVoxelPosition;

                            if (!neighborChunks.TryGetValue(neighborChunkCoordinate, out Chunk neighborChunk))
                                continue;
                            
                            neighborVoxel = neighborChunk.GetVoxel(neighborVoxelCoordinate);
                        }
                        else
                        {
                            neighborVoxel = chunk.GetVoxel(neighborVoxelCoordinate);
                        }

                        if(neighborVoxel.Type != Voxel.VoxelTypeEnum.Air)
                            continue;

                        Color color = GetFaceColor(voxel.Type, face.Normal);

                        AddFace(surface, new Vector3(x,y,z), face, color);

                        hasGeometry = true;
                    }
                }
            }
        }

        if (!hasGeometry)
            return new ArrayMesh();

        return surface.Commit();;
    }

    /*
    public static Dictionary<Vector3I, ArrayMesh> BuildMeshes(Dictionary<Vector3I, Chunk > chunks, Dictionary<Vector3I,Chunk> neighborChunks)
    {
        Dictionary<Vector3I, ArrayMesh> arrayMeshes = new();
        foreach((Vector3I coordinate, Chunk chunk) in chunks)
        {
            Dictionary<Vector3I, Chunk> neighbors = new();
            foreach (Vector3I neighborSides in Chunk.CHUNK_SIDES)
            {
                if (!neighborChunks.TryGetValue(coordinate + neighborSides, out Chunk neighborChunk))
                    continue;

                neighbors.Add(coordinate + neighborSides, chunk);
            }

            ArrayMesh arrayMesh = BuildMesh(coordinate, chunk, neighbors);
            arrayMeshes.Add(coordinate, arrayMesh);
        }

        return arrayMeshes;
    }
    */
    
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

    public static Color GetFaceColor(Voxel.VoxelTypeEnum type, Vector3 normal)
    {
        return type switch
        {
            Voxel.VoxelTypeEnum.Grass when normal == Vector3.Up =>
                new Color(0.25f, 0.65f, 0.18f),

            Voxel.VoxelTypeEnum.Grass =>
                new Color(0.40f, 0.29f, 0.17f),

            Voxel.VoxelTypeEnum.Dirt =>
                new Color(0.45f, 0.27f, 0.13f),

            Voxel.VoxelTypeEnum.Stone =>
                new Color(0.48f, 0.48f, 0.50f),

            _ => Colors.Magenta
        };
    }	
}
