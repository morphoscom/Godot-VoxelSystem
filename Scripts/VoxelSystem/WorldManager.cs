using Godot;
using System.Collections.Generic;
using Profiler;
using System;

namespace VoxelSystem;

public partial class WorldManager : Node
{
	private ColumnsStorage _columnStorage;
	private ITerrainGenerator _terrainGenerator;
	private ColumnTracker _columnTracker;
	private ChunkRenderer _chunkRenderer;
	private TaskScheduler _taskScheduler;
	
	private RandomNumberGenerator _randomNumberGenerator = new();
	private int _seed;

	public void UpdateChunks()
	{
		//	//
		foreach (Vector2I storageColumnsToAdd in _columnTracker.StorageAdded)
		{
			_taskScheduler.SendToGenerating(storageColumnsToAdd);
		}
		
		/*
		foreach (Vector2I storageColumnsToRemove in columnCoordinates.StorageRemoved)
		{
			_columnStorage.RemoveColumn(storageColumnsToRemove);
		}

		foreach (Vector2I renderColumnsToRemove in columnCoordinates.RenderRemoved)
		{
			Column column = _columnStorage.GetColumn(renderColumnsToRemove);

			Dictionary<Vector3I,Chunk> chunks = column.GetAllChunks();

			foreach (Vector3I coordinate in chunks.Keys)
			{
				_chunkRenderer.RemoveMesh(coordinate);
			}
		}
		*/
	}

	private void OnColumnGenerated(Vector2I coordinate, Column column)
	{
		GD.Print("test");
		_columnStorage.PrintColumns();
		_columnStorage.AddColumn(coordinate, column);

		if (!_columnTracker.RenderAdded.Contains(coordinate))
			return;

		Dictionary<Vector2I, Column> neighborColumns = _columnStorage.GetNeighborColumns(coordinate);

		Dictionary<Vector3I, Chunk> chunks = column.GetAllChunks();

		foreach((Vector3I chunkCoord, Chunk chunk) in chunks)
		{
			Dictionary<Vector3I, Chunk> neighborChunks = new();

			foreach(Vector3I chunkSide in Chunk.CHUNK_SIDES)
			{
				Column neighborColumn = column;

				if (chunkSide.Y == 0)
					neighborColumn = neighborColumns.GetValueOrDefault(new Vector2I(chunkSide.X + chunkCoord.X, chunkSide.Z + chunkCoord.Z));

				Vector3I neighborChunkCoord = chunkSide + chunkCoord;
				Chunk neighborChunk = neighborColumn.GetChunk(neighborChunkCoord); 

				neighborChunks.Add(neighborChunkCoord, neighborChunk);
			}
			
			_taskScheduler.SendToMeshing(chunkCoord, chunk, neighborChunks);
		}
	}

	private void OnChunkMeshed(Vector3I coordinate, ArrayMesh arrayMesh)
	{
		_chunkRenderer.AddMesh(coordinate, arrayMesh);
	}

    public override void _PhysicsProcess(double delta)
    {
        _columnTracker.Update();

		if (_columnTracker.StorageAdded.Count != 0 || _columnTracker.StorageRemoved.Count != 0)
		{
			UpdateChunks();
		}

		_taskScheduler.Update();

		//
    }

	public override void _Ready()
    {
		_columnStorage = new();

		_randomNumberGenerator.Randomize();
		_seed = (int)_randomNumberGenerator.Seed;
		_terrainGenerator = new NoiseTerrainGenerator(_seed);
		
		Node3D target = GetNodeOrNull<Node3D>("../Camera3D");
		_columnTracker = new() {Target = target};

		_chunkRenderer = new(this);

		_taskScheduler = new TaskScheduler(_terrainGenerator);
		_taskScheduler.ColumnGenerated += OnColumnGenerated;
		_taskScheduler.ChunkMeshed += OnChunkMeshed;

		WorldProfiler.SubscribeToGDLoggerWatch();
    }
}