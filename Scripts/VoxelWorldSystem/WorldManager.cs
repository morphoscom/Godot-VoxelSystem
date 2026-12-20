using Godot;
using GodotAdvancedLogger.addons.godot_advanced_logger.core.ui;
using System.Collections.Generic;

using Profiler;

public partial class WorldManager : Node
{
	private ChunkTracker _chunkTracker;
	private ChunkRenderer _chunkRender;
	private IGenerateChunk _terrainGenerator;
	private ChunkStorage _chunkStorage;
	private WorldProfiler _worldProfiler;
	private RandomNumberGenerator _randomNumberGenerator = new();
	private ulong _seed;

	private void GenerateSeed()
	{
		_randomNumberGenerator.Randomize();
		_seed = _randomNumberGenerator.Seed;
	}

	private void UpdateNeighborMesh(Vector3I coordinate)
	{
		Chunk chunk = _chunkStorage.GetChunk(coordinate); 

		ChunkMesher chunkMesher = new();
		ArrayMesh neighborArrayMesh = chunkMesher.BuildMesh(chunk, coordinate, _chunkStorage.GetChunk);

		_chunkRender.UpdateMesh(neighborArrayMesh, coordinate);
	}

	private void CreateChunkAndMesh(List<Vector3I> coordinatesToAdd)
	{
		foreach (Vector3I coordinate in coordinatesToAdd)
		{
			_worldProfiler.StartStopWatch($"ChunkGeneration");

			Chunk chunk = _terrainGenerator.GenerateChunk(coordinate, _seed);

			_chunkStorage.AddChunk(chunk, coordinate);

			ChunkMesher chunkMesher = new();
			ArrayMesh arrayMesh = chunkMesher.BuildMesh(chunk, coordinate, _chunkStorage.GetChunk);

			foreach (Vector3I neighborCoordinate in chunkMesher.GetNeighborsCoordinates())
			{
				UpdateNeighborMesh(neighborCoordinate);
			}

			_chunkRender.AddMesh(arrayMesh, coordinate);

			_worldProfiler.StopStopWatch($"ChunkGeneration");
			_worldProfiler.DrawChunkBox($"ChunkGeneration", coordinate);
		}
	}

	private void RemoveChunkAndMesh(List<Vector3I> coordinatesToRemove)
	{
		foreach (Vector3I coordinate in coordinatesToRemove)
		{
			_chunkStorage.RemoveChunk(coordinate);

			_chunkRender.RemoveMesh(coordinate);
		}
	}

	private void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		CreateChunkAndMesh(coordinatesToAdd);
		
		RemoveChunkAndMesh(coordinatesToRemove);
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

		_chunkRender = GetNode<ChunkRenderer>("ChunkRender");

		_terrainGenerator = new FlatTerrainGenerator();
		GenerateSeed();

		_chunkStorage = new ChunkStorage();

		_worldProfiler = new WorldProfiler();

		DebugScreen.Instance?.Watch("Chunk Generation | Total (ms)",
			() => _worldProfiler.GetTotalTime("ChunkGeneration"));

		DebugScreen.Instance?.Watch("Chunk Generation | Min (ms)",
			() => _worldProfiler.GetMinTime("ChunkGeneration"));

		DebugScreen.Instance?.Watch("Chunk Generation | Max (ms)",
			() => _worldProfiler.GetMaxTime("ChunkGeneration"));

		DebugScreen.Instance?.Watch("Chunk Generation | Average (ms)",
			() => _worldProfiler.GetAverageTime("ChunkGeneration"));
			
		DebugScreen.Instance?.Watch("Chunk Generation | P95 (ms)",
			() => _worldProfiler.GetPercentileTime("ChunkGeneration", 95));

		DebugScreen.Instance?.Watch("Chunk Generation | Count",
			() => _worldProfiler.GetCount("ChunkGeneration"));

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

		_chunkTracker.Start();
    }
}