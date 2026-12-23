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
	public int Radius {get;set;} = 2;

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
