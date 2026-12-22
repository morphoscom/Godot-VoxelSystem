using Godot;
using System;
using System.Collections.Generic;

namespace VoxelWorldSystem;
public partial class ChunkTracker : Node
{
	[Export]
	public byte Radius = 5;
	[Export]
	public Node3D target;
	public event Action<List<Vector3I>, List<Vector3I>> CoordinatesChanged; 
	private bool isOn = false;
	private Vector3I _targetCoordinate;
	private HashSet<Vector3I> _visibleCoordinates = new();
	private bool isInit = false;

	public void Start()
	{
		SetPhysicsProcess(isOn = true);
	}

	public void Stop()
	{
		SetPhysicsProcess(isOn = false);
	}

	// должны быть хешсеты вместо листов
	private void TargetChunkCoordinateChanged()
	{
		List<Vector3I> _coordinatesToAdd = new();
		List<Vector3I> _coordinatesToRemove = new();

		HashSet<Vector3I> newVisibleCoordinates = new();

		for(int coordX = _targetCoordinate.X - Radius; coordX <= _targetCoordinate.X + Radius; coordX++)
		{
			for(int coordY = _targetCoordinate.Y - Radius; coordY <= _targetCoordinate.Y + Radius; coordY++)
			{
				for(int coordZ = _targetCoordinate.Z - Radius; coordZ <= _targetCoordinate.Z + Radius; coordZ++)
				{
					int dx = coordX - _targetCoordinate.X;
					int dy = coordY - _targetCoordinate.Y;
					int dz = coordZ - _targetCoordinate.Z;

					if (dx * dx + dy * dy + dz * dz <= Radius * Radius)
					{
						newVisibleCoordinates.Add(new Vector3I(coordX,coordY,coordZ));
					}
				}
			}
		}

		foreach (Vector3I coordinate in newVisibleCoordinates)
		{
			if (!_visibleCoordinates.Contains(coordinate))
			{
				// chunks to add
				_coordinatesToAdd.Add(coordinate);
			}
		}

		foreach (Vector3I coordinate in _visibleCoordinates)
		{
			if (!newVisibleCoordinates.Contains(coordinate))
			{
				// chunks to add
				_coordinatesToRemove.Add(coordinate);
			}
		}

		_visibleCoordinates = newVisibleCoordinates;
		
		CoordinatesChanged?.Invoke(_coordinatesToAdd,_coordinatesToRemove);
	}

    public override void _Ready()
    {
        SetPhysicsProcess(isOn);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (target == null)
			return;

		Vector3 position = target.GlobalPosition;

		Vector3I newCoordinate = new Vector3I(Mathf.FloorToInt(position.X / Chunk.SIZE),
											Mathf.FloorToInt(position.Y / Chunk.SIZE),
											Mathf.FloorToInt(position.Z / Chunk.SIZE));

		if (_targetCoordinate == newCoordinate && isInit)
		{
			return;
		}

		isInit = true;

		_targetCoordinate = newCoordinate;
		TargetChunkCoordinateChanged();
    }
}
