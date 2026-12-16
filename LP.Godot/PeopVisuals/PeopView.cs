using Godot;
using System.Drawing;
using LP;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.Utils;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;

public partial class PeopView : FallableView
{
	private Sprite2D _sprite = null!;
	public IPeop? Peop { get; private set; }

	public override void __Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
		InputPickable = true;
	}
	
	public void Initialize(IGameContext gameContext, IPeop peop)
	{
		Peop = peop;
		var visual = gameContext.GetService<PeopVisualManager>().FindOrDefault(peop.TypeId);
		var displaySize = BoardView.PeopDisplaySize.ToVector2();
		_sprite.SetScaledTextureRegion(visual.Texture, new Rectangle(0, 0, 128, 128), displaySize);
		visual.Physics.ApplyTo(this, displaySize);
		
		OnStartDragging += _ => gameContext?.GetService<AudioController>().PlaySfx(AudioFiles.SfxTwe);
		OnStopDragging += _ =>gameContext?.GetService<AudioController>().PlaySfx(AudioFiles.SfxEet);
	}
}
