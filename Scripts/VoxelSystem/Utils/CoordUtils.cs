using Godot;

namespace VoxelSystem;

public static class CoordUtils
{
    public static int PosToCoord(float value)
	{
		return Mathf.FloorToInt(value / Chunk.SIZE);
	}
	public static Vector2I PosToCoord(Vector2 position)
	{
		return new Vector2I(PosToCoord(position.X),
							PosToCoord(position.Y));
	}
	public static Vector3I PosToCoord(Vector3 position)
	{
		return new Vector3I(PosToCoord(position.X),
							PosToCoord(position.Y),
							PosToCoord(position.Z));
	}

	public static int CoordToPos(int value)
	{
		return value * Chunk.SIZE;
	}
	public static Vector2I CoordToPos(Vector2I position)
	{
		return position * Chunk.SIZE;
	}
	public static Vector3I CoordToPos(Vector3I position)
	{
		return position * Chunk.SIZE;
	}
}