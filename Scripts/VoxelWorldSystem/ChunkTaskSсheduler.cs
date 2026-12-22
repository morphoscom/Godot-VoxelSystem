using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace VoxelWorldSystem;
public class ChunkTaskScheduler
{
	private class CoordinateAndTask
	{
		public Vector3I Coordinate;
		public Task<DataMesh> Task;


		public CoordinateAndTask(Vector3I coordinate, Task<DataMesh> task)
		{
			Coordinate = coordinate;
			Task = task;
		}
	}

	public event Action<Vector3I, Chunk, ArrayMesh> ChunkGenerated;

	private int _maxConcurrentTasks = 2;
	private readonly Queue<CoodinateAndNeighborChunks> _pendingChunks = new();
	private int _activeTasks = 0;
	private readonly List<CoordinateAndTask> _runningTasks = new();
	private readonly IGenerateChunk _terrainGenerator;
	private readonly ulong _seed;

	public ChunkTaskScheduler(IGenerateChunk terrainGenerator, ulong seed)
	{
		_terrainGenerator = terrainGenerator;
		_seed = seed;
	}

	public void AddChunk(Vector3I coordinate, Dictionary<Vector3I,Chunk> neighborChunk)
	{
		_pendingChunks.Enqueue(new CoodinateAndNeighborChunks(coordinate, neighborChunk));
	}

	public void Update()
	{
		for (int i = _runningTasks.Count - 1; i >= 0; i--)
		{
			CoordinateAndTask chunkTask = _runningTasks[i];
			Task<DataMesh> task = chunkTask.Task;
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
				DataMesh dataMesh = task.Result;
				
				ChunkGenerated?.Invoke(coordinate, dataMesh.Chunk, dataMesh.ArrayMesh);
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
			CoodinateAndNeighborChunks data = _pendingChunks.Dequeue();

			_activeTasks++;

			Task<DataMesh> task = Task.Run(() =>
			{
				Chunk chunk = _terrainGenerator.GenerateChunk(data.Coordinate, _seed);

				if (chunk == null)
				{	
					throw new Exception(
						$"GenerateChunk вернул null для координаты {data.Coordinate}"
					);
				}
				ArrayMesh arrayMesh = ChunkMesher.BuildMesh(chunk ,data.Coordinate, data.NeighborChunks);

				return new DataMesh(chunk, arrayMesh);
			});

			CoordinateAndTask chunkTask = new(data.Coordinate, task);

			_runningTasks.Add(chunkTask);
		}	
	}
}
