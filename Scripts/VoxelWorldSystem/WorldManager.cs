using Godot;
using GodotAdvancedLogger.addons.godot_advanced_logger.core.ui;
using System.Collections.Generic;

using Profiler;

public partial class WorldManager : Node
{
	private ChunkTracker _chunkTracker;
	private ChunkRenderer _chunkRenderer;
	private IGenerateChunk _terrainGenerator;
	private ChunkStorage _chunkStorage;
	private WorldProfiler _worldProfiler;
	private ChunkTaskScheduler _chunkTaskScheduler;
	private RandomNumberGenerator _randomNumberGenerator = new();
	private ulong _seed;

	private void GenerateSeed()
	{
		_randomNumberGenerator.Randomize();
		_seed = _randomNumberGenerator.Seed;
	}

	// проходиться только по бокову срезу чанка чтобы обновить соседний чанк [-]
	private void UpdateNeighborMesh(Vector3I coordinate)
	{
		Chunk chunk = _chunkStorage.GetChunk(coordinate); 

		ChunkMesher chunkMesher = new();
		ArrayMesh neighborArrayMesh = chunkMesher.BuildMesh(chunk, coordinate, _chunkStorage.GetChunk);

		_chunkRenderer.UpdateMesh(neighborArrayMesh, coordinate);
	}

	// Сократить переберение вокселей до одного раза, а не два в генерации и построении меша [-]
	/*
	private void CreateChunkAndMesh(List<Vector3I> coordinatesToAdd)
	{
		foreach (Vector3I coordinate in coordinatesToAdd)
		{
			_worldProfiler.StartStopWatch($"ChunkGeneration");

			///////////////////////// Body /////////////////////////
			Chunk chunk = _terrainGenerator.GenerateChunk(coordinate, _seed);

			_chunkStorage.AddChunk(chunk, coordinate);

			ChunkMesher chunkMesher = new();
			ArrayMesh arrayMesh = chunkMesher.BuildMesh(chunk, coordinate, _chunkStorage.GetChunk);

			foreach (Vector3I neighborCoordinate in chunkMesher.GetNeighborsCoordinates())
			{
				UpdateNeighborMesh(neighborCoordinate);
			}

			_chunkRenderer.AddMesh(arrayMesh, coordinate);
			///////////////////////// Body /////////////////////////

			_worldProfiler.StopStopWatch($"ChunkGeneration");
			_worldProfiler.DrawChunkBox($"ChunkGeneration", coordinate);
		}
	}
	*/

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

		ChunkMesher chunkMesher = new();
		ArrayMesh arrayMesh = chunkMesher.BuildMesh(chunk, coordinate, _chunkStorage.GetNeighborChunks(coordinate));

		foreach (Vector3I neighborCoordinate in chunkMesher.GetNeighborsCoordinates())
		{
			UpdateNeighborMesh(neighborCoordinate);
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

		_terrainGenerator = new FlatTerrainGenerator();
		GenerateSeed();

		_chunkStorage = new ChunkStorage();

		_worldProfiler = new WorldProfiler();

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

		_chunkTaskScheduler = new ChunkTaskScheduler(_terrainGenerator, _seed);
		_chunkTaskScheduler.ChunkGenerated += OnChunkGenerated;

		_chunkTracker.Start();
    }

    public override void _Process(double delta)
    {
        _chunkTaskScheduler.Update();
    }

}