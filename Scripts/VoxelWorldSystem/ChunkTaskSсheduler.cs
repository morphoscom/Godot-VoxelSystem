using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ChunkTaskScheduler
{
	private int _maxConcurrentTasks = 2;
	// pending - в ожидании 
	private readonly Queue<Vector3I> _pendingChunks = new();
	private int _activeTasks = 0;
	private readonly List<Task<Chunk>> _runningTasks = new();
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
			Task<Chunk> task = _runningTasks[i];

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

			Task<Chunk> task = Task.Run(() =>
			{
				return _terrainGenerator.GenerateChunk(coordinate, _seed);
			});

			_runningTasks.Add(task);
		}	
	}
}
