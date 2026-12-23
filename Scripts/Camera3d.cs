using Godot;

public partial class Camera3d : Camera3D
{
    [Export] public float MouseSensitivity = 0.002f;
    [Export] public float MoveSpeed = 5.0f;

    private float _rotationX = 0.0f;

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // Освобождаем мышь
        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            return;
        }

        // Захватываем мышь при нажатии ЛКМ
        if (@event is InputEventMouseButton mouseButton &&
            mouseButton.ButtonIndex == MouseButton.Left &&
            mouseButton.Pressed &&
            Input.MouseMode == Input.MouseModeEnum.Visible)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
            return;
        }

        // Вращение камеры
        if (@event is InputEventMouseMotion mouseMotion &&
            Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            _rotationX -= mouseMotion.Relative.Y * MouseSensitivity;
            _rotationX = Mathf.Clamp(
                _rotationX,
                -Mathf.Pi / 2,
                Mathf.Pi / 2
            );

            Rotation = new Vector3(_rotationX, Rotation.Y, Rotation.Z);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 forward = -GlobalTransform.Basis.Z;
        Vector3 right = GlobalTransform.Basis.X;

        // Убираем вертикальный наклон
        forward.Y = 0;
        right.Y = 0;

        forward = forward.Normalized();
        right = right.Normalized();

        Vector3 direction = Vector3.Zero;
        MoveSpeed = 5.0f;

        if (Input.IsKeyPressed(Key.W))
            direction += forward;

        if (Input.IsKeyPressed(Key.S))
            direction -= forward;

        if (Input.IsKeyPressed(Key.A))
            direction -= right;

        if (Input.IsKeyPressed(Key.D))
            direction += right;

        if (Input.IsKeyPressed(Key.Space))
            direction += Vector3.Up;

        if (Input.IsKeyPressed(Key.C))
            direction += Vector3.Down;

        if (Input.IsKeyPressed(Key.Shift))
            MoveSpeed = MoveSpeed * 5;

        direction = direction.Normalized();

        GlobalPosition += direction * MoveSpeed * (float)delta;
    }
}