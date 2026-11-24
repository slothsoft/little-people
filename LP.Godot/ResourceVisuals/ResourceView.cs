using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Utils;

public partial class ResourceView : RigidBody2D
{
	private Sprite2D _sprite = null!;
	private CollisionShape2D _collisionShape2D = null!;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
		_sprite.SetScaleToTargetSize(new Vector2((float)BoardView.TileDisplaySize.X / 2, (float)BoardView.TileDisplaySize.Y / 2));
		
		_collisionShape2D = GetNode<CollisionShape2D>("CollisionShape2D");
		_collisionShape2D.Scale = _sprite.Scale;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
