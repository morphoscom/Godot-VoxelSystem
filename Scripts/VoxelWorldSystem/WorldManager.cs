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
	private WorldProfiler _worldProfiler = new();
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

		DebugConsole.Register(
			"chunk_tracker_start",
			args =>
			{
				_chunkTracker.Start();
				return "ChunkTracker started.";
			},
			"Stops ChunkTracker",
			"chunk_tracker_start"
		);

		DebugConsole.Register(
			"chunk_tracker_stop",
			args =>
			{
				_chunkTracker.Stop();
				return "ChunkTracker stopped.";
			},
			"Stops ChunkTracker",
			"chunk_tracker_stop"
		);

		_chunkRenderer = GetNode<ChunkRenderer>("ChunkRenderer");

		GenerateSeed();

		DebugScreen.Instance?.Watch("Chunk Generation | Total (ms)",
			() => _worldProfiler.GetTotalTime("ChunkGeneration").ToString("F2"));

		DebugScreen.Instance?.Watch("Chunk Generation | Min (ms)",
			() => _worldProfiler.GetMinTime("ChunkGeneration").ToString("F2"));

		DebugScreen.Instance?.Watch("Chunk Generation | Max (ms)",
			() => _worldProfiler.GetMaxTime("ChunkGeneration").ToString("F2"));

		DebugScreen.Instance?.Watch("Chunk Generation | Average (ms)",
			() => _worldProfiler.GetAverageTime("ChunkGeneration").ToString("F2"));
			
		DebugScreen.Instance?.Watch("Chunk Generation | P95 (ms)",
			() => _worldProfiler.GetPercentileTime("ChunkGeneration", 95).ToString("F2"));

		DebugScreen.Instance?.Watch("Chunk Generation | Count",
			() => _worldProfiler.GetCount("ChunkGeneration").ToString("F2"));

		DebugConsole.Register(
			"draw_debug_on",
			args =>
			{
				_worldProfiler.DrawDebugOn();
				return "draw_debug_3d is on.";
			},
			"Draw Debug 3D On",
			"draw_debug_on"
		);

		DebugConsole.Register(
			"draw_debug_off",
			args =>
			{
				_worldProfiler.DrawDebugOff();
				return "draw_debug_3d is off.";
			},
			"Draw Debug 3D Off",
			"draw_debug_off"
		);

		_chunkTaskScheduler.ChunkGenerated += OnChunkGenerated;

		_chunkTracker.Start();
    }

    public override void _Process(double delta)
    {
        _chunkTaskScheduler.Update();
    }

}