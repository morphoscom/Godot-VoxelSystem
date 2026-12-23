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
		foreach (Vector2I columnToAdd in columnsToAdd)
		{
			Dictionary<Vector3I,Chunk> chunks = _terrainGenerator.GenerateChunk(columnToAdd);

			foreach ((Vector3I coordinate, Chunk chunk) in chunks)
			{
				_chunkStorage.AddChunk(coordinate, chunk);

				Dictionary<Vector3I, Chunk> neighborChunks = _chunkStorage.GetNeighborChunks(coordinate);

				ArrayMesh arrayMesh = ChunkMesher.BuildMesh(coordinate, chunk, neighborChunks);	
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

		//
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