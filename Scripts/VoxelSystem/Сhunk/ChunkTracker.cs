using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ChunkTracker
{
	private bool _isUpdate = true;
	private bool _isFirst = true;
	private Vector3I _targetChunkCoordinate = Vector3I.Zero;
	private ITerrainGenerator _terrainGenerator;

	public ChunkTracker(ITerrainGenerator terrainGenerator)
	{
		_terrainGenerator = terrainGenerator;
	}

	public Node3D Target {get;set;} = null; 
	public int Radius {get;set;} = 5;

	public void StartUpdate() => _isUpdate = true;
	public void StopUpdate() => _isUpdate = false;

	public void Update()
	{
		if (Target == null || _isUpdate == false)
			return;

		Vector3 targetPosition = Target.GlobalPosition;

		Vector3I newTargetChunkCoordinate = new Vector3I(Mathf.FloorToInt(targetPosition.X / Chunk.SIZE),
											Mathf.FloorToInt(targetPosition.Y / Chunk.SIZE),
											Mathf.FloorToInt(targetPosition.Z / Chunk.SIZE));

		if (_targetChunkCoordinate == newTargetChunkCoordinate && !_isFirst)
			return;

		_isFirst = false;

		_targetChunkCoordinate = newTargetChunkCoordinate;

		TargetChunkCoordinateChanged();
	}

	// должны быть хешсеты вместо листов
	private void TargetChunkCoordinateChanged()
	{
		Dictionary<Vector3I,Chunk> chunkToAdd = new();

		for(int chunkCoordX = _targetChunkCoordinate.X - Radius; chunkCoordX <= _targetChunkCoordinate.X + Radius; chunkCoordX++)
		{
			for(int chunkCoordZ = _targetChunkCoordinate.Z - Radius; chunkCoordZ <= _targetChunkCoordinate.Z + Radius; chunkCoordZ++)
			{
				int dx = chunkCoordX - _targetChunkCoordinate.X;
				int dz = chunkCoordZ - _targetChunkCoordinate.Z;

				if (dx * dx + dz * dz <= Radius * Radius)
				{
					int minVoxelPosY = -1 * _terrainGenerator.Amplitude + _terrainGenerator.Offset;
					int maxVoxelPosY = 1 * _terrainGenerator.Amplitude + _terrainGenerator.Offset;

					Dictionary<Vector2I, int> heightCoords = new();
					for (int voxelCoordX = 0; voxelCoordX >= Chunk.SIZE - 1; voxelCoordX++)
					{
						for (int voxelCoordZ = 0; voxelCoordZ >= Chunk.SIZE - 1; voxelCoordZ++)
						{
							int voxelPosY = _terrainGenerator.GetVoxelYValue(
								Chunk.CoordinateToPosition(new Vector2I(chunkCoordX,chunkCoordZ)));

							heightCoords.Add(new Vector2I(voxelCoordX,voxelCoordZ), voxelPosY);

							minVoxelPosY = Math.Min(maxVoxelPosY, voxelPosY);
							maxVoxelPosY = Math.Max(minVoxelPosY, voxelPosY);
						}
					}

					Dictionary<Vector3I, Chunk> newChunks = new();
					for (int ChunkCoordY = ChunkStorage.PositionToCoordinate(maxVoxelPosY);
								ChunkCoordY >= ChunkStorage.PositionToCoordinate(minVoxelPosY);
								ChunkCoordY--)
					{
						Vector3I chunkCoordinate = new(chunkCoordX, ChunkCoordY, chunkCoordZ);
						Chunk newChunk = new Chunk();

						for(int x = 0; x >= Chunk.SIZE - 1; x++)
						{
							for(int z = 0; z >= Chunk.SIZE - 1; z++)
							{
								if(!heightCoords.TryGetValue(new Vector2I(x,z), out int y))
									throw new KeyNotFoundException($"Высота под координатой {new Vector2I(x,z)} не найдена.");

								newChunk.AddVoxel(new Vector3I(x, y, z), new Voxel());
							}
						} 
						
						DebugDraw3D.DrawBox(chunkCoordinate,Quaternion.Identity,
							new Vector3(15.9F, 15.9F, 15.9F), Colors.Blue, false, 15.0F);

						newChunks.Add(chunkCoordinate, newChunk);
					}
				}
			}
		}

		/*
		List<Vector3I> _coordinatesToAdd = new();
		List<Vector3I> _coordinatesToRemove = new();

		foreach (Vector3I coordinate in circleChunkCoordinates)
		{
			if (!_visibleCoordinates.Contains(coordinate))
			{
				// chunks to add
				_coordinatesToAdd.Add(coordinate);
			}
		}

		foreach (Vector3I coordinate in _visibleCoordinates)
		{
			if (!circleChunkCoordinates.Contains(coordinate))
			{
				// chunks to add
				_coordinatesToRemove.Add(coordinate);
			}
		}

		_visibleCoordinates = circleChunkCoordinates;
		
		CoordinatesChanged?.Invoke(_coordinatesToAdd,_coordinatesToRemove);
		*/
	}
}
