using Godot;
using System;
using System.Collections.Generic;

public partial class WorldManager : Node
{
	private Dictionary<Vector3I,Chunk> _chunksToAdd = new();
	private List<Vector3I> _chunksToRemove = new();
	private ChunkTracker _chunkWatcher;
	private ChunkRenderer _chunkRender;
	private ITerrainGenerate _terrainGenerator;
	private ChunkStorage _chunkStorage;

	public void StartInstruments()
	{
		_chunkWatcher.Start();
	}

	private Dictionary<Vector3I,ArrayMesh> BuildMeshes(Dictionary<Vector3I,Chunk> addedChunks)
	{
		Dictionary<Vector3I, (Chunk originChunk, Dictionary<Vector3I,Chunk> neighborChunks)> data = new(); 

		foreach ((Vector3I coordinate, Chunk chunk) in addedChunks)
		{
			data.Add(coordinate,(chunk, _chunkStorage.GetNeighborChunks(coordinate)));
		}

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = ChunkMesher.BuildMeshes(data);

		return arrayMeshes;
	}

	private void CreateChunksAndMeshes(List<Vector3I> coordinatesToAdd)
	{

		_chunksToAdd = _chunkStorage.CreateChunksFromVectors(coordinatesToAdd);

		Dictionary<Vector3I,Chunk> addedChunks = _terrainGenerator.GenerateTerrainForChunks(_chunksToAdd);

		_chunkStorage.AddChunks(addedChunks);

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = BuildMeshes(addedChunks);

		_chunkRender.AddMeshes(arrayMeshes);
		
		//edit neighbors chunks
		_chunksToAdd.Clear();
		foreach (Vector3I coordinate in coordinatesToAdd)
		{
			Dictionary<Vector3I, Chunk> chunkNeighbors = _chunkStorage.GetNeighborChunks(coordinate);
			foreach((Vector3I chunkCoordinate, Chunk chunk) in chunkNeighbors)
			{
				_chunksToAdd.Add(chunkCoordinate,chunk);
			}
		}
	}

	private void RemoveChunksAndMeshes(List<Vector3I> coordinatesToRemove)
	{
		_chunksToRemove = _chunkStorage.RemoveChunksFromVectors(coordinatesToRemove);

		_chunkRender.RemoveMeshes(_chunksToRemove);
	}

	// TODO: Добавить обновление соседних затронутых чанков
	private void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		CreateChunksAndMeshes(coordinatesToAdd);
		
		RemoveChunksAndMeshes(coordinatesToRemove);
	}
	public override void _Ready()
    {
        _chunkWatcher = GetNode<ChunkTracker>("ChunkWatcher");
		_chunkWatcher.CoordinatesChanged += OnCoordinatesChanged;

		_chunkRender = GetNode<ChunkRenderer>("ChunkRender");

		_terrainGenerator = new NoiseTerrainGenerator();
		_terrainGenerator.RandomizeNoiseSeed();

		_chunkStorage = new ChunkStorage();

		StartInstruments();
    }
}