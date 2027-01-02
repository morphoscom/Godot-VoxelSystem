using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace VoxelSystem;

public class TaskScheduler
{
	private record class ChunkAndNeighborChunks(Vector3I Coordinate, Chunk Chunk, Dictionary<Vector3I, Chunk> NeighborChunks);
	private record class CoordinateAndTaskColumn(Vector2I Coordinate, Task<Column> Task);
	private record class CoordinateAndTaskMesh(Vector3I Coordinate, Task<ArrayMesh> Task);

	private readonly Queue<Vector2I> _pendingCoordsToGenerate = new();
	private readonly Queue<ChunkAndNeighborChunks> _pendingCoordsToMesh = new();
	private int _maxConcurrentTasks = 2;
	private readonly List<CoordinateAndTaskColumn> _runningTasksToGenerate = new();
	private readonly List<CoordinateAndTaskMesh> _runningTasksToMesh = new();
	private readonly ITerrainGenerator _terrainGenerator;
	private readonly int _seed;

	public event Action<(Vector2I, Column)> ChunkGenerated;
	public event Action<(Vector3I, ArrayMesh)> ChunkMeshed;

	public TaskScheduler(ITerrainGenerator terrainGenerator)
	{
		_terrainGenerator = terrainGenerator;
	}

	public void SendToGenerating(Vector2I coordinate)
	{
		_pendingCoordsToGenerate.Enqueue(coordinate);
	}

	public void SendToMeshing(Vector3I coordinate, Chunk chunk, Dictionary<Vector3I,Chunk> neighborChunks)
	{
		_pendingCoordsToMesh.Enqueue(new ChunkAndNeighborChunks(coordinate, chunk, neighborChunks));
	}

	public void Update()
	{
		for (int i = _runningTasksToGenerate.Count - 1; i >= 0; i--)
		{
			CoordinateAndTaskColumn coordinateAndTask = _runningTasksToGenerate[i];

			Vector2I coordinate = coordinateAndTask.Coordinate;
			Task<Column> task = coordinateAndTask.Task;

			if (!task.IsCompleted)
				continue;

			if (task.IsFaulted)
			{
				GD.PushError($"Chunk generation failed: {task.Exception}");
			}
			else if (task.IsCanceled)
			{
				GD.PushError($"Chunk generation was canceled.");
			}
			else
			{	
				ChunkGenerated?.Invoke((coordinate, task.Result));
			}

			_runningTasksToGenerate.RemoveAt(i);
		}

		for (int i = _runningTasksToMesh.Count - 1; i >= 0; i--)
		{
			CoordinateAndTaskMesh coordinateAndTask = _runningTasksToMesh[i];

			Vector3I coordinate = coordinateAndTask.Coordinate;
			Task<ArrayMesh> task = coordinateAndTask.Task;

			if (!task.IsCompleted)
				continue;

			if (task.IsFaulted)
			{
				GD.PushError($"Chunk generation failed: {task.Exception}");
			}
			else if (task.IsCanceled)
			{
				GD.PushError($"Chunk generation was canceled.");
			}
			else
			{	
				ChunkMeshed?.Invoke((coordinate, task.Result));
			}

			_runningTasksToMesh.RemoveAt(i);
		}

		ProcessQueue();
	}

	private void ProcessQueue()
	{
		while (_pendingCoordsToGenerate.Count > 0 && _runningTasksToGenerate.Count < _maxConcurrentTasks)
		{
			Vector2I Coordinate = _pendingCoordsToGenerate.Dequeue();

			Task<Column> task = Task.Run(() =>
			{
				Column column = _terrainGenerator.GenerateColumn(Coordinate);

				ArgumentNullException.ThrowIfNull(column);

				return column;
			});

			_runningTasksToGenerate.Add(new CoordinateAndTaskColumn(Coordinate, task));
		}

		while (_pendingCoordsToMesh.Count > 0 && _runningTasksToMesh.Count < _maxConcurrentTasks)
		{
			ChunkAndNeighborChunks data = _pendingCoordsToMesh.Dequeue();

			Task<ArrayMesh> task = Task.Run(() =>
			{
				ArrayMesh arrayMesh = ChunkMesher.BuildMesh(data.Coordinate, data.Chunk, data.NeighborChunks);

				ArgumentNullException.ThrowIfNull(arrayMesh);

				return arrayMesh;
			});

			_runningTasksToMesh.Add(new CoordinateAndTaskMesh(data.Coordinate, task));
		}	
	}
}
