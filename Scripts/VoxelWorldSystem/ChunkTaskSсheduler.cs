using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ChunkTaskScheduler
{
	private class ChunkTask
	{
		public Vector3I Coordinate;
		public Task<Chunk> Task;
	}

	public event Action<Chunk, Vector3I> ChunkGenerated;

	private int _maxConcurrentTasks = 2;
	// pending - в ожидании 
	private readonly Queue<Vector3I> _pendingChunks = new();
	private int _activeTasks = 0;
	private readonly List<ChunkTask> _runningTasks = new();
	private readonly IGenerateChunk _terrainGenerator;
	private readonly ulong _seed;

	public ChunkTaskScheduler(IGenerateChunk terrainGenerator, ulong seed)
	{
		_terrainGenerator = terrainGenerator;
		_seed = seed;
	}

	public void AddChunk(Vector3I coordinate)
	{
		_pendingChunks.Enqueue(coordinate);
	}

	public void Update()
	{
		for (int i = _runningTasks.Count - 1; i >= 0; i--)
		{
			ChunkTask chunkTask = _runningTasks[i];
			Task<Chunk> task = chunkTask.Task;
			Vector3I coordinate = chunkTask.Coordinate;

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
				Chunk chunk = task.Result;
				ChunkGenerated?.Invoke(chunk, coordinate);
			}

			_runningTasks.RemoveAt(i);
			_activeTasks--;
		}

		ProcessQueue();
	}

	private void ProcessQueue()
	{
		while (_pendingChunks.Count > 0 && _activeTasks < _maxConcurrentTasks)
		{
			Vector3I coordinate = _pendingChunks.Dequeue();

			_activeTasks++;

			Task<DataMesh> task = Task.Run(() =>
			{
				Chunk chunk = _terrainGenerator.GenerateChunk(coordinate, _seed);
				ArrayMesh
				return 
			});

			ChunkTask chunkTask = new() {Coordinate = coordinate, Task = task};

			_runningTasks.Add(chunkTask);
		}	
	}
}
