using Godot;

namespace LP.GodotGame.BoardVisuals;

public partial class CameraController : Camera2D
{
	// WASD movement
	[Export]
	public float BaseSpeed { get; set; } = 5700f;
	[Export]
	public float ZoomSpeedFactor { get; set; } = 1f;
	[Export]
	public float Acceleration { get; set; } = 2000f;

	// Mouse wheel zoom
	[Export]
	public float ZoomStep { get; set; } = 0.1f;
	[Export]
	public float MinZoom { get; set; } = 0.25f;
	[Export]
	public float MaxZoom { get; set; } = 3.0f;

	private Vector2 _velocity = Vector2.Zero;
	
	public override void _Process(double delta)
	{
		var focusedControl = GetViewport().GuiGetFocusOwner();
		if (focusedControl is LineEdit or TextEdit)
		{
			// these controls need all the keys they can get to write
			return;
		}
		
		var direction = Vector2.Zero;

		// TODO: we should not probably allow to change these
		if (Input.IsKeyPressed(Key.W))
			direction.Y -= 1;

		if (Input.IsKeyPressed(Key.S))
			direction.Y += 1;

		if (Input.IsKeyPressed(Key.A))
			direction.X -= 1;

		if (Input.IsKeyPressed(Key.D))
			direction.X += 1;

		direction = direction.Normalized();

		var speed = BaseSpeed / Zoom.X * ZoomSpeedFactor;
		
		var targetVelocity = direction * speed;

		_velocity = _velocity.MoveToward(
			targetVelocity,
			Acceleration * (float)delta
		);

		Position += _velocity * (float)delta;
	}
	private bool _isDragging;

	public override void _UnhandledInput(InputEvent @event)
	{
		var focusedControl = GetViewport().GuiGetFocusOwner();
		if (focusedControl is LineEdit or TextEdit)
		{
			// these controls need all the keys they can get to write
			return;
		}
		
		if (@event is InputEventMouseButton mouseButton)
		{
			if (mouseButton.ButtonIndex == MouseButton.Right)
			{
				_isDragging = mouseButton.Pressed;
			}

			if (mouseButton.Pressed)
			{
				if (mouseButton.ButtonIndex == MouseButton.WheelUp)
					ChangeZoom(1 + ZoomStep);

				if (mouseButton.ButtonIndex == MouseButton.WheelDown)
					ChangeZoom(1 - ZoomStep);
			}
		}
		
		if (@event is InputEventMouseMotion motion && _isDragging)
		{
			Position -= motion.Relative / Zoom;
		}
	}
	
	private void ChangeZoom(float factor)
	{
		var oldMousePosition = GetGlobalMousePosition();
		
		var newZoom = Mathf.Clamp(
			Zoom.X * factor,
			MinZoom,
			MaxZoom
		);
		Zoom = Vector2.One * newZoom;

		var newMousePosition = GetGlobalMousePosition();
		Position += oldMousePosition - newMousePosition;
	}
}
