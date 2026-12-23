using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ChunkTracker
{
	private bool _isUpdate = true;
	private bool _isFirst = true;
	private Vector3I _targetChunkCoordinate = Vector3I.Zero;
	private List<Vector2I> _columnCoordsInCircle = new();

	public Node3D Target {get;set;} = null; 
	public int Radius {get;set;} = 2;

	public void StartUpdate() => _isUpdate = true;
	public void StopUpdate() => _isUpdate = false;

	public (List<Vector2I>, List<Vector2I>) Update()
	{
		if (Target == null || _isUpdate == false)
			return (new(), new());

		Vector3 targetPosition = Target.GlobalPosition;

		Vector3I newTargetChunkCoordinate = ChunkStorage.PosToCoord(targetPosition);

		if (_targetChunkCoordinate == newTargetChunkCoordinate && !_isFirst)
			return (new(), new());

		_isFirst = false;

		_targetChunkCoordinate = newTargetChunkCoordinate;

		return TargetChunkCoordinateChanged();
	}

	private (List<Vector2I>, List<Vector2I>) TargetChunkCoordinateChanged()
	{
		List<Vector2I> newColumnCoordsInCircle = new();

		for(int columnCoordX = _targetChunkCoordinate.X - Radius; columnCoordX <= _targetChunkCoordinate.X + Radius; columnCoordX++)
		{
			for(int columnCoordZ = _targetChunkCoordinate.Z - Radius; columnCoordZ <= _targetChunkCoordinate.Z + Radius; columnCoordZ++)
			{
				int dx = columnCoordX - _targetChunkCoordinate.X;
				int dz = columnCoordZ - _targetChunkCoordinate.Z;

				if (dx * dx + dz * dz <= Radius * Radius)
				{
					newColumnCoordsInCircle.Add(new Vector2I(columnCoordX, columnCoordZ));
				}
			}
		}

		List<Vector2I> columnCoordsToAdd = new();
		List<Vector2I> columnCoordsToRemove = new();

		foreach (Vector2I coordinate in newColumnCoordsInCircle)
		{
			if (!_columnCoordsInCircle.Contains(coordinate))
			{
				columnCoordsToAdd.Add(coordinate);
			}
		}

		foreach (Vector2I coordinate in _columnCoordsInCircle)
		{
			if (!newColumnCoordsInCircle.Contains(coordinate))
			{
				columnCoordsToRemove.Add(coordinate);
			}
		}

		_columnCoordsInCircle = newColumnCoordsInCircle;
		
		return (columnCoordsToAdd, columnCoordsToRemove);
	}
}
