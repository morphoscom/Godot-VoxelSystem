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

	public void UpdateChunks(List<Vector2I> columnsToAdd, List<Vector2I> columnsToRemove)
	{
		Dictionary<Vector3I,Chunk> Chunks = new();
		foreach (Vector2I column in columnsToAdd)
		{
			Dictionary<Vector3I, Chunk> newChunks = _terrainGenerator.GenerateChunk(column);
			foreach ((Vector3I coordinate, Chunk chunk) in newChunks)
			{
				Chunks.Add(coordinate,chunk);
				DebugDraw3D.DrawBox(ChunkStorage.CoordToPos(coordinate),
					Quaternion.Identity, new Vector3(16, 16, 16), Colors.Blue, false, 5f);
			}
		}
	}

    public override void _PhysicsProcess(double delta)
    {
        (List<Vector2I> columnCoordsToAdd, List<Vector2I> columnCoordsToRemove) = _chunkTracker.Update();

		if (columnCoordsToAdd.Count != 0 || columnCoordsToRemove.Count != 0)
		{
			UpdateChunks(columnCoordsToAdd, columnCoordsToRemove);
		}
    }

	public override void _Ready()
    {
		_chunkStorage = new();

		_randomNumberGenerator.Randomize();
		_seed = (int)_randomNumberGenerator.Seed;
		_terrainGenerator = new NoiseTerrainGenerator(_seed);
		
		Node3D target = GetNodeOrNull<Node3D>("Camera3D");
		_chunkTracker = new() {Target = target};
    }
}