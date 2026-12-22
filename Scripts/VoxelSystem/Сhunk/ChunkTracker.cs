using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ChunkTracker
{
	private bool _isUpdate = false;
	private bool _isFirst = true;
	private Vector3I _targetCoordinate = Vector3I.Zero;

	public ChunkTracker()

	public Node3D Target {get;set;} = null; 
	public int Radius {get;set;} = 5;

	public void StartUpdate() => _isUpdate = true;
	public void StopUpdate() => _isUpdate = false;

	public void Update()
	{
		if (Target == null || _isUpdate == false)
			return;

		Vector3 targetPosition = Target.GlobalPosition;

		Vector3I newTargetCoordinate = new Vector3I(Mathf.FloorToInt(targetPosition.X / Chunk.SIZE),
											Mathf.FloorToInt(targetPosition.Y / Chunk.SIZE),
											Mathf.FloorToInt(targetPosition.Z / Chunk.SIZE));

		if (_targetCoordinate == newTargetCoordinate && !_isFirst)
			return;

		_isFirst = false;

		_targetCoordinate = newTargetCoordinate;

		TargetChunkCoordinateChanged();
	}

	// должны быть хешсеты вместо листов
	private void TargetChunkCoordinateChanged()
	{
		HashSet<Vector2I> circleChunkCoordinates = new();

		for(int coordX = _targetCoordinate.X - Radius; coordX <= _targetCoordinate.X + Radius; coordX++)
		{
			for(int coordZ = _targetCoordinate.Z - Radius; coordZ <= _targetCoordinate.Z + Radius; coordZ++)
			{
				int dx = coordX - _targetCoordinate.X;
				int dz = coordZ - _targetCoordinate.Z;

				if (dx * dx + dz * dz <= Radius * Radius)
				{
					circleChunkCoordinates.Add(new Vector2I(coordX,coordZ));
				}
			}
		}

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
	}

    public override void _Ready()
    {
        SetPhysicsProcess(isOn);
    }

    public override void _PhysicsProcess(double delta)
    {

    }
}
