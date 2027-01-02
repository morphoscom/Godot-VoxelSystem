using Godot;
using System;
using System.Collections.Generic;

namespace VoxelSystem;
public class ColumnsStorage
{
	private readonly Dictionary<Vector2I, Column> _columns = new();

	public void AddColumn(Vector2I coordinate, Column column)
	{
		ArgumentNullException.ThrowIfNull(column);

		if (_columns.ContainsKey(coordinate))
			throw new ArgumentException($" столбец по координатам {coordinate} уже существует.");

		_columns.Add(coordinate, column);
	}

	public void RemoveColumn(Vector2I coordinate)
	{
		if (!_columns.ContainsKey(coordinate))
			throw new ArgumentException($"Столбец {coordinate} не найден.");

		_columns.Remove(coordinate);
	}

	public Column GetColumn(Vector2I coordinate)
	{
		if (!_columns.TryGetValue(coordinate, out Column column))
			throw new ArgumentException($"Столбец {coordinate} не найден.");

		return column;
	}

	public Dictionary<Vector2I, Column> GetNeighborColumns(Vector2I coordinate)
	{	
		Dictionary<Vector2I, Column> neighborColumns = new();

		foreach (Vector2I neighborSide in Column.COLUMN_SIDES)
		{
			if (!_columns.TryGetValue(neighborSide + coordinate, out Column column))
				continue;
			
			neighborColumns.Add(coordinate + neighborSide, column);
		}

		return neighborColumns;
	}

	public void PrintColumns()
	{
		GD.Print(string.Join(",", _columns));
	}
}
