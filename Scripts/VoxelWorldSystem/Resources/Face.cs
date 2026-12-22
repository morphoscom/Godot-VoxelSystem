using Godot;
namespace VoxelWorldSystem;
public struct Face
{
	public Vector3I Direction {get;}
	public Vector3 A {get;}
	public Vector3 B {get;}
	public Vector3 C {get;}
	public Vector3 D {get;}
	public Vector3 Normal {get;}

	public Face(Vector3I direction, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
	{
		Direction = direction;
		A = a;
		B = b;
		C = c;
		D = d;
		Normal = normal;
	}
}
