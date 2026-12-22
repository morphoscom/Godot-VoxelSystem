using Godot;
using System.Collections.Generic;

namespace VoxelSystem;

public partial class WorldManager : Node
{
 	//private ChunkTracker _chunkTracker = new();
	private ChunkStorage _chunkStorage = new();
	//private ChunkRenderer _chunkRenderer;
	//rivate IGenerateChunk _terrainGenerator = new FlatTerrainGenerator();
	//private ChunkTaskScheduler _chunkTaskScheduler;
	
	private RandomNumberGenerator _randomNumberGenerator = new();
	private ulong _seed;

	public override void _Ready()
    {
        _chunkTracker = GetNode<ChunkTracker>("ChunkWatcher");
		_chunkTracker.CoordinatesChanged += OnCoordinatesChanged;

		_chunkRenderer = GetNode<ChunkRenderer>("ChunkRenderer");

		GenerateSeed();

		_chunkStorage = new ChunkStorage();

		_chunkTaskScheduler = new ChunkTaskScheduler(_terrainGenerator, _seed);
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