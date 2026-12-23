using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ChunkTracker
{
	private bool _isUpdate = true;
	private bool _isFirst = true;
	private Vector3I _targetChunkCoordinate = Vector3I.Zero;
	private List<Vector2I> _storageColumnCoords = new();
	private List<Vector2I> _renderColumnCoords = new();

	public Node3D Target {get;set;} = null; 
	public int Radius {get;set;} = 2;

	public void StartUpdate() => _isUpdate = true;
	public void StopUpdate() => _isUpdate = false;

	public ((List<Vector2I>, List<Vector2I>),(List<Vector2I>, List<Vector2I>)) Update()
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

	private ((List<Vector2I>, List<Vector2I>),(List<Vector2I>, List<Vector2I>)) TargetChunkCoordinateChanged()
	{
		List<Vector2I> newStorageColumnCoords = GetColumnCoords(1);
		List<Vector2I> newRenderColumnCoords = GetColumnCoords();

		List<Vector2I> StorageCoordsToAdd = GetChanges(newStorageColumnCoords, _storageColumnCoords);
		List<Vector2I> StorageCoordsToRemove = GetChanges(_storageColumnCoords, newStorageColumnCoords);
		List<Vector2I> RenderCoordsToAdd = GetChanges(newRenderColumnCoords, _renderColumnCoords);
		List<Vector2I> RenderCoordsToRemove = GetChanges(_renderColumnCoords, newRenderColumnCoords);

		_storageColumnCoords = newStorageColumnCoords;
		_renderColumnCoords = newRenderColumnCoords;
		
		return ((StorageCoordsToAdd, StorageCoordsToRemove),(RenderCoordsToAdd, RenderCoordsToRemove));
	}

	private List<Vector2I> GetColumnCoords(int offset = 0)
	{
		List<Vector2I> newColumnCoords = new();

		for(int columnCoordX = _targetChunkCoordinate.X - Radius + offset; columnCoordX <= _targetChunkCoordinate.X + Radius + offset; columnCoordX++)
		{
			for(int columnCoordZ = _targetChunkCoordinate.Z - Radius + offset; columnCoordZ <= _targetChunkCoordinate.Z + Radius + offset; columnCoordZ++)
			{
				int dx = columnCoordX - _targetChunkCoordinate.X;
				int dz = columnCoordZ - _targetChunkCoordinate.Z;

				if (dx * dx + dz * dz <= (Radius + offset) * (Radius + offset))
				{
					newColumnCoords.Add(new Vector2I(columnCoordX, columnCoordZ));
				}
			}
		}

		return newColumnCoords;
	}

	private List<Vector2I> GetChanges(List<Vector2I> newColumnCoords, List<Vector2I> columnCoords)
	{
		List<Vector2I> columnCoordsToChange = new();

		foreach (Vector2I coordinate in newColumnCoords)
		{
			if (!columnCoords.Contains(coordinate))
			{
				columnCoordsToChange.Add(coordinate);
			}
		}

		return columnCoordsToChange;
	}
}
