using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ChunkTracker
{
	private bool _isUpdate = true;
	private bool _isFirst = true;
	private Vector3I _targetChunkCoordinate = Vector3I.Zero;
	private List<Vector2I> _coordinatesInCircle = new();

	public Node3D Target {get;set;} = null; 
	public int Radius {get;set;} = 1;

	public void StartUpdate() => _isUpdate = true;
	public void StopUpdate() => _isUpdate = false;

	public (List<Vector2I>, List<Vector2I>) Update()
	{
		if (Target == null || _isUpdate == false)
			return (new(), new());

		Vector3 targetPosition = Target.GlobalPosition;

		Vector3I newTargetChunkCoordinate = new Vector3I(Mathf.FloorToInt(targetPosition.X / Chunk.SIZE),
											Mathf.FloorToInt(targetPosition.Y / Chunk.SIZE),
											Mathf.FloorToInt(targetPosition.Z / Chunk.SIZE));

		if (_targetChunkCoordinate == newTargetChunkCoordinate && !_isFirst)
			return (new(), new());;

		_isFirst = false;

		_targetChunkCoordinate = newTargetChunkCoordinate;

		return TargetChunkCoordinateChanged();
	}

	// должны быть хешсеты вместо листов
	private (List<Vector2I>, List<Vector2I>) TargetChunkCoordinateChanged()
	{
		List<Vector2I> newCoordinatesInCircle = new();

		for(int chunkCoordX = _targetChunkCoordinate.X - Radius; chunkCoordX <= _targetChunkCoordinate.X + Radius; chunkCoordX++)
		{
			for(int chunkCoordZ = _targetChunkCoordinate.Z - Radius; chunkCoordZ <= _targetChunkCoordinate.Z + Radius; chunkCoordZ++)
			{
				int dx = chunkCoordX - _targetChunkCoordinate.X;
				int dz = chunkCoordZ - _targetChunkCoordinate.Z;

				if (dx * dx + dz * dz <= Radius * Radius)
				{
					newCoordinatesInCircle.Add(new Vector2I(chunkCoordX, chunkCoordZ));
					/*
					int minVoxelPosY = int.MaxValue;
					int maxVoxelPosY = int.MinValue;

					// Здесь получаем координаты высот
					Dictionary<Vector2I, int> heightCoords = new();
					for (int voxelCoordX = 0; voxelCoordX <= Chunk.SIZE - 1; voxelCoordX++)
					{
						for (int voxelCoordZ = 0; voxelCoordZ <= Chunk.SIZE - 1; voxelCoordZ++)
						{
							int voxelPosY = _terrainGenerator.GetVoxelYValue(
								Chunk.CoordinateToPosition(new Vector2I(chunkCoordX,chunkCoordZ)) +
															new Vector2I(voxelCoordX,voxelCoordZ));

							heightCoords.Add(new Vector2I(voxelCoordX,voxelCoordZ), voxelPosY);
						
							minVoxelPosY = Math.Min(minVoxelPosY, voxelPosY);
							maxVoxelPosY = Math.Max(maxVoxelPosY, voxelPosY);
						}
					}

					//Dictionary<Vector3I, Chunk> newChunks = new();
					for (int ChunkCoordY = ChunkStorage.PositionToCoordinate(maxVoxelPosY);
								ChunkCoordY >= ChunkStorage.PositionToCoordinate(minVoxelPosY);
								ChunkCoordY--)
					{
						Vector3I chunkCoordinate = new(chunkCoordX, ChunkCoordY, chunkCoordZ);
						Chunk newChunk = new Chunk();

						for(int x = 0; x <= Chunk.SIZE - 1; x++)
						{
							for(int z = 0; z <= Chunk.SIZE - 1; z++)
							{
								if(!heightCoords.TryGetValue(new Vector2I(x,z), out int voxelPosY))
									throw new KeyNotFoundException($"Высота под координатой {new Vector2I(x,z)} не найдена.");

								if (voxelPosY < ChunkStorage.CoordinateToPosition(chunkCoordinate.Y) ||
									voxelPosY > ChunkStorage.CoordinateToPosition(chunkCoordinate.Y) + Chunk.SIZE)
									continue;

								int voxelCoordY = voxelPosY - ChunkStorage.CoordinateToPosition(chunkCoordinate.Y);
								newChunk.AddVoxel(new Vector3I(x, voxelCoordY, z), new Voxel());

								DebugDraw3D.DrawBox(new Vector3I(x,voxelCoordY,z) + ChunkStorage.CoordinateToPosition(chunkCoordinate),Quaternion.Identity,
									new Vector3(1, 1, 1), Colors.Green, false, 15.0F);
							}
						} 

						GD.Print($"{maxVoxelPosY} макс высота вокселя");
						GD.Print($"{minVoxelPosY} мин высота вокселя");
						GD.Print($"{ChunkCoordY} высота чанка");
						DebugDraw3D.DrawBox(ChunkStorage.CoordinateToPosition(new Vector3I(chunkCoordX,ChunkCoordY,chunkCoordZ)),Quaternion.Identity,
							new Vector3(16, 16, 16), Colors.Green, false, 15.0F);

						//newChunks.Add(chunkCoordinate, newChunk);
					}
					*/
				}
			}
		}

		List<Vector2I> coordinatesToAdd = new();
		List<Vector2I> coordinatesToRemove = new();

		foreach (Vector2I coordinate in newCoordinatesInCircle)
		{
			if (!_coordinatesInCircle.Contains(coordinate))
			{
				// chunks to add
				coordinatesToAdd.Add(coordinate);
			}
		}

		foreach (Vector2I coordinate in _coordinatesInCircle)
		{
			if (!newCoordinatesInCircle.Contains(coordinate))
			{
				// chunks to add
				coordinatesToRemove.Add(coordinate);
			}
		}

		_coordinatesInCircle = newCoordinatesInCircle;

		return (coordinatesToAdd, coordinatesToRemove);
	}
}
