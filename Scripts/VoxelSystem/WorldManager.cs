using Godot;
using System.Collections.Generic;

namespace VoxelSystem;

public partial class WorldManager : Node
{
	private ChunkStorage _chunkStorage;
	private ITerrainGenerator _terrainGenerator;
	private ChunkTracker _chunkTracker;
	private ChunkRenderer _chunkRenderer;
	
	private RandomNumberGenerator _randomNumberGenerator = new();
	private int _seed;

	// Стоит создать контейнеры и обробатывать чанки по столбцам
	public void UpdateChunks(ColumnCoordinates columnCoordinates)
	{
		foreach (Vector2I storageColumnsToAdd in columnCoordinates.StorageAdded)
		{
			Dictionary<Vector3I,Chunk> chunks = _terrainGenerator.GenerateChunk(storageColumnsToAdd);

			foreach ((Vector3I coordinate, Chunk chunk) in chunks)
			{
				_chunkStorage.AddChunk(coordinate, chunk);
			}

		}

		foreach (Vector2I renderColumnsToAdd in columnCoordinates.RenderAdded)
		{
			Dictionary<Vector3I,Chunk> chunks = _chunkStorage.GetColumnChunks(renderColumnsToAdd);

			foreach ((Vector3I coordinate, Chunk chunk) in chunks)
			{
				
				Dictionary<Vector3I,Chunk> neighborChunks = _chunkStorage.GetNeighborChunks(coordinate);

				ArrayMesh arrayMesh = ChunkMesher.BuildMesh(coordinate, chunk, neighborChunks);

				_chunkRenderer.AddMesh(coordinate, arrayMesh);
			}
		}

		foreach (Vector2I storageColumnsToRemove in columnCoordinates.StorageRemoved)
		{
			_chunkStorage.RemoveColumnChunks(storageColumnsToRemove);
		}

		foreach (Vector2I renderColumnsToRemove in columnCoordinates.RenderRemoved)
		{
			Dictionary<Vector3I,Chunk> chunks = _chunkStorage.GetColumnChunks(renderColumnsToRemove);

			foreach (Vector3I coordinate in chunks.Keys)
			{
				_chunkRenderer.RemoveMesh(coordinate);
			}
		}
	}

    public override void _PhysicsProcess(double delta)
    {
        ColumnCoordinates columnCoordinates = _chunkTracker.Update();

		if (columnCoordinates.StorageAdded.Count != 0 || columnCoordinates.StorageRemoved.Count != 0)
		{
			UpdateChunks(columnCoordinates);
		}

		//
    }

	public override void _Ready()
    {
		_chunkStorage = new();

		_randomNumberGenerator.Randomize();
		_seed = (int)_randomNumberGenerator.Seed;
		_terrainGenerator = new NoiseTerrainGenerator(_seed);
		
		Node3D target = GetNodeOrNull<Node3D>("../Camera3D");
		_chunkTracker = new() {Target = target};

		_chunkRenderer = new(this);
    }
}