using Godot;
using System.Collections.Generic;

namespace VoxelSystem;
public class ColumnTracker
{
	private bool _isUpdate = true;
	private bool _isFirst = true;
	private Vector3I _targetChunkCoordinate = Vector3I.Zero;
	private List<Vector2I> _storageColumnCoords = new();
	private List<Vector2I> _renderColumnCoords = new();

	public Node3D Target {get;set;} = null; 
	public int Radius {get;set;} = 10;
	public List<Vector2I> StorageAdded {get; private set;} = new();
	public List<Vector2I> StorageRemoved {get; private set;} = new();
	public List<Vector2I> RenderAdded {get; private set;} = new();
	public List<Vector2I> RenderRemoved {get; private set;} = new();

	public void StartUpdate() => _isUpdate = true;
	public void StopUpdate() => _isUpdate = false;

	public void Update()
	{
		if (Target == null || _isUpdate == false)
			return;

		Vector3 targetPosition = Target.GlobalPosition;

		Vector3I newTargetChunkCoordinate = CoordUtils.PosToCoord(targetPosition);

		if (_targetChunkCoordinate == newTargetChunkCoordinate && !_isFirst)
			return;

		_isFirst = false;

		_targetChunkCoordinate = newTargetChunkCoordinate;

		TargetChunkCoordinateChanged();
	}

	private void TargetChunkCoordinateChanged()
	{
		List<Vector2I> newStorageColumnCoords = GetColumnCoords(1);
		List<Vector2I> newRenderColumnCoords = GetColumnCoords();

		StorageAdded = GetChanges(newStorageColumnCoords, _storageColumnCoords);
		StorageRemoved = GetChanges(_storageColumnCoords, newStorageColumnCoords);
		RenderAdded = GetChanges(newRenderColumnCoords, _renderColumnCoords);
		RenderRemoved = GetChanges(_renderColumnCoords, newRenderColumnCoords);
		
		_storageColumnCoords = newStorageColumnCoords;
		_renderColumnCoords = newRenderColumnCoords;
	}

	private List<Vector2I> GetColumnCoords(int offset = 0)
	{
		List<Vector2I> newColumnCoords = new();

		int radius = Radius + offset;

		for(int columnCoordX = _targetChunkCoordinate.X - radius; columnCoordX <= _targetChunkCoordinate.X + radius; columnCoordX++)
		{
			for(int columnCoordZ = _targetChunkCoordinate.Z - radius; columnCoordZ <= _targetChunkCoordinate.Z + radius; columnCoordZ++)
			{
				int dx = columnCoordX - _targetChunkCoordinate.X;
				int dz = columnCoordZ - _targetChunkCoordinate.Z;

				if (dx * dx + dz * dz <= radius * radius)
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
