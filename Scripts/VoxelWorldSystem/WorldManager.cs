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

	public void StartInstruments()
	{
		_chunkWatcher.Start();
	}

	private Dictionary<Vector3I,ArrayMesh> BuildMeshes(Dictionary<Vector3I,Chunk> addedChunks)
	{
		Dictionary<Vector3I, (Chunk originChunk, Dictionary<Vector3I,Chunk> neighborChunks)> data = new(); 

		foreach ((Vector3I coordinate, Chunk chunk) in addedChunks)
		{
			data.Add(coordinate,(chunk, ChunkStorage.GetNeighborChunks(coordinate)));
		}

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = ChunkMesher.BuildMeshes(data);

		return arrayMeshes;
	}

	private void CreateChunksAndMeshes(List<Vector3I> coordinatesToAdd)
	{
		_chunksToAdd = ChunkStorage.CreateChunksFromVectors(coordinatesToAdd);

		Dictionary<Vector3I,Chunk> addedChunks = _terrainGenerator.GenerateTerrainForChunks(_chunksToAdd);

		ChunkStorage.AddChunks(addedChunks);

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = BuildMeshes(addedChunks);

		_chunkRender.AddMeshes(arrayMeshes);
	}

	private void RemoveChunksAndMeshes(List<Vector3I> coordinatesToRemove)
	{
		_chunksToRemove = ChunkStorage.RemoveChunksFromVectors(coordinatesToRemove);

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

		StartInstruments();
    }
}