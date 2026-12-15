using Godot;
using System.Collections.Generic;
using System.Linq; // Linq нужно убрать после TODO
using System.Diagnostics;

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

	// TODO: Поменять чтобы не весь чанк соседний передавать, а только срез грани [-]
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
	}

	private void RemoveChunksAndMeshes(List<Vector3I> coordinatesToRemove)
	{
		_chunksToRemove = _chunkStorage.RemoveChunksFromVectors(coordinatesToRemove);

		_chunkRender.RemoveMeshes(_chunksToRemove);
	}


	// TODO: Убрать ToList() заменив словарь на IEnurable [-]
	private void UpdateNeighborsMeshes(List<Vector3I> coordinates)
	{
		Dictionary<Vector3I,Chunk> chunks = new();

		foreach (Vector3I coordinate in coordinates)
		{
			Dictionary<Vector3I, Chunk> neighborChunks = _chunkStorage.GetNeighborChunks(coordinate);
			foreach((Vector3I chunkCoordinate, Chunk chunk) in neighborChunks)
			{
				chunks.TryAdd(chunkCoordinate,chunk);
			}
		}

		_chunkRender.RemoveMeshes(chunks.Keys.ToList());

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = BuildMeshes(chunks);

		_chunkRender.AddMeshes(arrayMeshes);
	}

	// TODO: Добавить обновление соседних затронутых чанков [-]
	private void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();

		CreateChunksAndMeshes(coordinatesToAdd);

		GD.Print($"СreateChunkAndMeshes: {stopwatch.Elapsed.TotalMilliseconds:F3} ms");

		UpdateNeighborsMeshes(coordinatesToAdd);
		
		RemoveChunksAndMeshes(coordinatesToRemove);

		UpdateNeighborsMeshes(coordinatesToRemove);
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