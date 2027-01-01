using Godot;
using System.Collections.Generic;
using Profiler;

namespace VoxelSystem;

public partial class WorldManager : Node
{
	private ColumnsStorage _columnStorage;
	private ITerrainGenerator _terrainGenerator;
	private ColumnTracker _columnTracker;
	private ChunkRenderer _chunkRenderer;
	
	private RandomNumberGenerator _randomNumberGenerator = new();
	private int _seed;

	// Стоит создать контейнеры и обробатывать чанки по столбцам
	public void UpdateChunks(ColumnCoordinates columnCoordinates)
	{
		//	//
		foreach (Vector2I storageColumnsToAdd in columnCoordinates.StorageAdded)
		{
			WorldProfiler.StartStopWatch("ColumnGeneration");

			Column column = _terrainGenerator.GenerateColumn(storageColumnsToAdd);

			_columnStorage.AddColumn(storageColumnsToAdd, column);

			WorldProfiler.StopStopWatch("ColumnGeneration");
		}

		
		
		foreach (Vector2I renderColumnsToAdd in columnCoordinates.RenderAdded)
		{
			WorldProfiler.StartStopWatch("ColumnRenderer");

			Column column = _columnStorage.GetColumn(renderColumnsToAdd);

			Dictionary<Vector2I, Column> neighborColumns = _columnStorage.GetNeighborColumns(renderColumnsToAdd);

			Dictionary<Vector3I, Chunk> chunks = column.GetAllChunks();

			foreach((Vector3I coordinate, Chunk chunk) in chunks)
			{
				Dictionary<Vector3I, Chunk> neighborChunks = new();

				foreach(Vector3I chunkSide in Chunk.CHUNK_SIDES)
				{
					Column neighborColumn = column;

					if (chunkSide.Y == 0)
						neighborColumn = neighborColumns.GetValueOrDefault(new Vector2I(chunkSide.X + coordinate.X, chunkSide.Z + coordinate.Z));

					Vector3I neighborChunkCoord = chunkSide + coordinate;
					Chunk neighborChunk = neighborColumn.GetChunk(neighborChunkCoord); 

					neighborChunks.Add(neighborChunkCoord, neighborChunk);
				}
				

				ArrayMesh arrayMesh = ChunkMesher.BuildMesh(coordinate, chunk, neighborChunks);

				_chunkRenderer.AddMesh(coordinate, arrayMesh);
			}

			WorldProfiler.StopStopWatch("ColumnRenderer");
		}

		
		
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
	}

    public override void _PhysicsProcess(double delta)
    {
        ColumnCoordinates columnCoordinates = _columnTracker.Update();

		if (columnCoordinates.StorageAdded.Count != 0 || columnCoordinates.StorageRemoved.Count != 0)
		{
			UpdateChunks(columnCoordinates);
		}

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

		WorldProfiler.SubscribeToGDLoggerWatch();
    }
}