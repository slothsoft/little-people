using Godot;
using System;
using System.Drawing;
using LP;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Physics;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.Utils;
using LP.Utils;

public partial class PeopView : RigidBody2D
{
	private Sprite2D _sprite = null!;
	private ILogger _logger = null!;
	private IPeop? _peop;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
	}
	
	public void Initialize(IGameContext gameContext, IPeop peop)
	{
		_peop = peop;
		_logger = gameContext.Logger.OfType<PeopView>();
		
		var visual = gameContext.GetService<PeopVisualManager>().Find(peop.TypeId);
		visual ??= PeopVisual.Default;

		var displaySize = BoardView.PeopDisplaySize.ToVector2();
		_sprite.SetScaledTextureRegion(visual.Texture, new Rectangle(0, 0, 128, 128), displaySize);
		visual.Physics.ApplyTo(this, displaySize);
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
