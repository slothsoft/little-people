using System.Drawing;
using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.Utils;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;

namespace LP.GodotGame.ResourceVisuals;

public partial class ResourceView : FallableView
{
	private Sprite2D _sprite = null!;
	public IResource? Resource { get; private set; }
	
	public override void __Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
		InputPickable = true;
	}
	
	public void Initialize(IGameContext gameContext, IResource resource)
	{
		Resource = resource;
		var visual = gameContext.GetService<ResourceVisualManager>().FindOrDefault(resource.Id);
		var displaySize = BoardView.ResourceDisplaySize.ToVector2();
		_sprite.SetScaledTextureRegion(visual.Texture, new Rectangle(0, 0, 128, 128), displaySize);
		visual.Physics.ApplyTo(this, displaySize);
		
		OnStartDragging += _ => gameContext?.GetService<AudioController>().PlaySfx(AudioFiles.SfxTwe);
		OnStopDragging += _ =>gameContext?.GetService<AudioController>().PlaySfx(AudioFiles.SfxEet);
	}
}
