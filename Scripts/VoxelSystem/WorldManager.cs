using Godot;
using System.Collections.Generic;

namespace VoxelSystem;

public partial class WorldManager : Node
{
 	//private ChunkTracker _chunkTracker = new();
	private ChunkStorage _chunkStorage;
	private ITerrainGenerator _terrainGenerator;
	private ChunkTracker _chunkTracker;
	//private ChunkRenderer _chunkRenderer;
	//rivate IGenerateChunk _terrainGenerator = new FlatTerrainGenerator();
	//private ChunkTaskScheduler _chunkTaskScheduler;
	
	private RandomNumberGenerator _randomNumberGenerator = new();
	private int _seed;

	public override void _Ready()
    {
		

		_chunkStorage = new();

		_randomNumberGenerator.Randomize();
		_seed = (int)_randomNumberGenerator.Seed;
		_terrainGenerator = new NoiseTerrainGenerator(_seed);
		
		_chunkTracker = new(_terrainGenerator);
		Node3D target = GetNodeOrNull<Node3D>("Camera3D");
		_chunkTracker.Target = target;
		/*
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
		*/
    }

    public override void _Process(double delta)
    {
        _chunkTracker.Update();
    }
}