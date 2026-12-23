using Godot;
using System.Collections.Generic;

namespace VoxelSystem;

public partial class WorldManager : Node
{
	private ChunkStorage _chunkStorage;
	private ITerrainGenerator _terrainGenerator;
	private ChunkTracker _chunkTracker;
	
	private RandomNumberGenerator _randomNumberGenerator = new();
	private int _seed;

	public override void _Ready()
    {
		_chunkStorage = new();

		_randomNumberGenerator.Randomize();
		_seed = (int)_randomNumberGenerator.Seed;
		_terrainGenerator = new NoiseTerrainGenerator(_seed);
		
		Node3D target = GetNodeOrNull<Node3D>("Camera3D");
		_chunkTracker.Target = target;
    }

    public override void _PhysicsProcess(double delta)
    {
        (List<Vector2I> columnsToAdd, List<Vector2I> columnsToRemove) = _chunkTracker.Update();

		Dictionary<Vector3I,Chunk> Chunks = new();
		foreach (Vector2I column in columnsToAdd)
		{
			Dictionary<Vector3I, Chunk> newChunks = _terrainGenerator.GenerateChunk(column);
			foreach ((Vector3I coordinate, Chunk chunk) in newChunks)
			{
				Chunks.Add(coordinate,chunk);
			}
		}
    }
}