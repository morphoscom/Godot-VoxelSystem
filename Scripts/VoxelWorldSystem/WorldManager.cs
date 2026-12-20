using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class WorldManager : Node
{
	private Dictionary<Vector3I,Chunk> _chunksToAdd = new();
	private List<Vector3I> _chunksToRemove = new();
	private ChunkTracker _chunkTracker;
	private ChunkRenderer _chunkRender;
	private IGenerateChunk _terrainGenerator;
	private ChunkStorage _chunkStorage;
	private RandomNumberGenerator _randomNumberGenerator = new();
	private ulong _seed;

	private void GenerateSeed()
	{
		_randomNumberGenerator.Randomize();
		_seed = _randomNumberGenerator.Seed;
	}
	// добавить генерация сида
	//....

	private void UpdateNeighborMesh(Vector3I coordinate)
	{
		Chunk chunk = _chunkStorage.GetChunk(coordinate); 

		_chunkRender.RemoveMeshe(coordinate);

		ChunkMesher chunkMesher = new();
		ArrayMesh neighborArrayMesh = chunkMesher.BuildMesh(chunk, coordinate, _chunkStorage.GetChunk);

		_chunkRender.AddMesh(neighborArrayMesh, coordinate);
	}

	private void CreateChunkAndMesh(List<Vector3I> coordinatesToAdd)
	{
		foreach (Vector3I coordinate in coordinatesToAdd)
		{
			Chunk chunk = _terrainGenerator.GenerateChunk(coordinate, _seed);

			_chunkStorage.AddChunk(chunk, coordinate);

			ChunkMesher chunkMesher = new();
			ArrayMesh arrayMesh = chunkMesher.BuildMesh(chunk, coordinate, _chunkStorage.GetChunk);

			foreach (Vector3I neighborCoordinate in chunkMesher.GetNeighborsCoordinates())
			{
				UpdateNeighborMesh(neighborCoordinate);
			}

			_chunkRender.AddMesh(arrayMesh, coordinate);
		}
	}

	private void RemoveChunkAndMesh(List<Vector3I> coordinatesToRemove)
	{
		foreach (Vector3I coordinate in coordinatesToRemove)
		{
			_chunkStorage.RemoveChunk(coordinate);

			_chunkRender.RemoveMeshe(coordinate);
		}
	}

	// TODO: Добавить обновление соседних затронутых чанков
	private void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		CreateChunkAndMesh(coordinatesToAdd);
		
		RemoveChunkAndMesh(coordinatesToRemove);
	}
	public override void _Ready()
    {
        _chunkTracker = GetNode<ChunkTracker>("ChunkWatcher");
		_chunkTracker.CoordinatesChanged += OnCoordinatesChanged;

		_chunkRender = GetNode<ChunkRenderer>("ChunkRender");

		_terrainGenerator = new FlatTerrainGenerator();
		GenerateSeed();

		_chunkStorage = new ChunkStorage();

		_chunkTracker.Start();
    }
}