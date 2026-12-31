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
    private static readonly Face[] _voxelFaces =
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

    private static readonly Face[] _chunkFaces =
    {
        // Right (+X)
        new(
            new Vector3I(1, 0, 0),
            new Vector3(16, 0, 0),
            new Vector3(16, 16, 0),
            new Vector3(16, 16, 16),
            new Vector3(16, 0, 16),
            Vector3.Right
        ),

        // Left (-X)
        new(
            new Vector3I(-1, 0, 0),
            new Vector3(0, 0, 16),
            new Vector3(0, 16, 16),
            new Vector3(0, 16, 0),
            new Vector3(0, 0, 0),
            Vector3.Left
        ),

        // Top (+Y)
        new(
            new Vector3I(0, 1, 0),
            new Vector3(0, 16, 0),
            new Vector3(0, 16, 16),
            new Vector3(16, 16, 16),
            new Vector3(16, 16, 0),
            Vector3.Up
        ),

        // Bottom (-Y)
        new(
            new Vector3I(0, -1, 0),
            new Vector3(0, 0, 16),
            new Vector3(0, 0, 0),
            new Vector3(16, 0, 0),
            new Vector3(16, 0, 16),
            Vector3.Down
        ),

        // Front (+Z)
        new(
            new Vector3I(0, 0, 1),
            new Vector3(16, 0, 16),
            new Vector3(16, 16, 16),
            new Vector3(0, 16, 16),
            new Vector3(0, 0, 16),
            Vector3.Back
        ),

        // Back (-Z)
        new(
            new Vector3I(0, 0, -1),
            new Vector3(0, 0, 0),
            new Vector3(0, 16, 0),
            new Vector3(16, 16, 0),
            new Vector3(16, 0, 0),
            Vector3.Forward
        )
    }; 

    public static ArrayMesh BuildMesh(Vector3I coordinate, Chunk chunk, Dictionary<Vector3I,Chunk> neighborChunks)
    {
        ArgumentNullException.ThrowIfNull(chunk);

        if (chunk.IsEmpty())
            return BuildChunkMesh(coordinate, chunk, neighborChunks);

        return BuildVoxelMesh(coordinate, chunk, neighborChunks);
    }

    private static ArrayMesh BuildVoxelMesh(Vector3I coordinate, Chunk chunk, Dictionary<Vector3I,Chunk> neighborChunks)
    {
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
                    Vector3I voxelPosition = CoordUtils.CoordToPos(coordinate) + voxelCoordinate;

                    Voxel voxel = chunk.GetVoxel(voxelCoordinate);

                    if (voxel.Type == Voxel.VoxelTypeEnum.Air)
                        continue;

                    foreach(Face face in _voxelFaces)
                    {
                        Voxel neighborVoxel = voxel;

                        Vector3I neighborVoxelCoordinate = voxelCoordinate + face.Direction; 

                        if (neighborVoxelCoordinate.X < 0 || neighborVoxelCoordinate.X >= Chunk.SIZE ||
                            neighborVoxelCoordinate.Y < 0 || neighborVoxelCoordinate.Y >= Chunk.SIZE ||
                            neighborVoxelCoordinate.Z < 0 || neighborVoxelCoordinate.Z >= Chunk.SIZE)
                        {
                            Vector3I neighborChunkCoordinate = coordinate + face.Direction;
                            Vector3I neighborChunkPosition = CoordUtils.CoordToPos(neighborChunkCoordinate);

                            Vector3I neighborVoxelPosition = voxelPosition + face.Direction;

                            neighborVoxelCoordinate = neighborVoxelPosition - neighborChunkPosition;

                            if (neighborChunks.TryGetValue(neighborChunkCoordinate, out Chunk neighborChunk))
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

        return surface.Commit();
    }

    private static ArrayMesh BuildChunkMesh(Vector3I coordinate, Chunk chunk, Dictionary<Vector3I,Chunk> neighborChunks)
    {
        SurfaceTool surface = new();
        surface.Begin(Mesh.PrimitiveType.Triangles);

        bool hasGeometry = false;

        if (chunk._fillVoxelType == Voxel.VoxelTypeEnum.Air)
            return new ArrayMesh();

        foreach(Face face in _chunkFaces)
        {
            Vector3I neighborChunkCoord = coordinate + face.Direction;

            if (!neighborChunks.TryGetValue(neighborChunkCoord, out Chunk neighborChunk))
                throw new KeyNotFoundException($"Чанк по координатам {neighborChunkCoord} не найден.");

            if(neighborChunk._fillVoxelType != Voxel.VoxelTypeEnum.Air)
                continue;

            Color color = GetFaceColor(chunk._fillVoxelType, face.Normal);

            AddFace(surface, Vector3.Zero, face, color);

            hasGeometry = true;
        }

        if (!hasGeometry)
            return new ArrayMesh();

        return surface.Commit();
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

    private static Color GetFaceColor(Voxel.VoxelTypeEnum type, Vector3 normal)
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
