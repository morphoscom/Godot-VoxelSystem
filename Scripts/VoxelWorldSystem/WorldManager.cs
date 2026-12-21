using Godot;
using GodotAdvancedLogger.addons.godot_advanced_logger.core.ui;
using System.Collections.Generic;

using Profiler;

public partial class WorldManager : Node
{
	private ChunkTracker _chunkTracker;
	private ChunkRenderer _chunkRenderer;
	private IGenerateChunk _terrainGenerator = new FlatTerrainGenerator();
	private ChunkStorage _chunkStorage = new();
	private ChunkMesher _chunkMesher = new();
	private ChunkTaskScheduler _chunkTaskScheduler;
	private RandomNumberGenerator _randomNumberGenerator = new();
	private ulong _seed;

	private void GenerateSeed()
	{
		_randomNumberGenerator.Randomize();
		_seed = _randomNumberGenerator.Seed;
	}

	// проходиться только по бокову срезу чанка чтобы обновить соседний чанк [-]
	private void UpdateNeighborMesh(Vector3I coordinate, Chunk chunk)
	{
		Dictionary<Vector3I,Chunk> neighborChunks = _chunkStorage.GetNeighborChunks(coordinate);

		ArrayMesh neighborArrayMesh = _chunkMesher.BuildMesh(chunk, coordinate, neighborChunks);

		_chunkRenderer.UpdateMesh(neighborArrayMesh, coordinate);
	}

	private void RemoveChunkAndMesh(List<Vector3I> coordinatesToRemove)
	{
		foreach (Vector3I coordinate in coordinatesToRemove)
		{
			_chunkStorage.RemoveChunk(coordinate);

			_chunkRenderer.RemoveMesh(coordinate);
		}
	}

	private void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		foreach (Vector3I coordinate in coordinatesToAdd)
		{
			_chunkTaskScheduler.AddChunk(coordinate);
		}

		//CreateChunkAndMesh(coordinatesToAdd);
		
		RemoveChunkAndMesh(coordinatesToRemove);
	}

	private void OnChunkGenerated(Chunk chunk, Vector3I coordinate)
	{
		_chunkStorage.AddChunk(chunk, coordinate);

		Dictionary<Vector3I,Chunk> neighborChunks = _chunkStorage.GetNeighborChunks(coordinate);

		ArrayMesh arrayMesh = _chunkMesher.BuildMesh(chunk, coordinate, neighborChunks);

		foreach ((Vector3I neighborCoordinate, Chunk neighborChunk) in neighborChunks)
		{
			UpdateNeighborMesh(neighborCoordinate, neighborChunk);
		}

		_chunkRenderer.AddMesh(arrayMesh,coordinate);
	}

	public override void _Ready()
    {
        _chunkTracker = GetNode<ChunkTracker>("ChunkWatcher");
		_chunkTracker.CoordinatesChanged += OnCoordinatesChanged;

		_chunkRenderer = GetNode<ChunkRenderer>("ChunkRenderer");

		GenerateSeed();

		_chunkStorage = new ChunkStorage();

		_chunkTaskScheduler.ChunkGenerated += OnChunkGenerated;

		_chunkTracker.Start();

		WorldProfiler.SubscribeToGDLoggerWatch();
		WorldProfiler.AddChunkTrackerConsoleComands(_chunkTracker);
		WorldProfiler.AddWorldProfilerConsoleComands();
    }

    public override void _Process(double delta)
    {
        _chunkTaskScheduler.Update();
    }

}