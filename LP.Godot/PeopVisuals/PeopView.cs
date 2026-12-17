using Godot;
using System.Drawing;
using LP;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.PeopVisuals;
using LP.GodotGame.Utils;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;
using Color = Godot.Color;

[Tool]
public partial class PeopView : FallableView
{
	private static readonly Random Random = new Random();
	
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
		_sprite.SetScaledTextureRegion(visual.Texture, new Rectangle(Random.Shared.Next(0, 2) * 128, 0, 128, 128), displaySize);
		visual.Physics.ApplyTo(this, displaySize);
		
		var material = (ShaderMaterial)_sprite.Material.Duplicate();
		material.SetShaderParameter("birb_color", GetRandomBirbColor());
		_sprite.Material = material;

		
		OnStartDragging += _ => gameContext?.GetService<AudioController>().PlaySfx(AudioFiles.SfxTwe);
		OnStopDragging += _ =>gameContext?.GetService<AudioController>().PlaySfx(AudioFiles.SfxEet);
	}
	
	private static Color GetRandomBirbColor()
	{
		var hue = (float) Random.NextDouble();
		var saturation = 0.65f + (float)Random.NextDouble() * 0.25f;
		var value = 0.75f + (float)Random.NextDouble() * 0.2f;

		return Color.FromHsv(hue, saturation, value);
	}
}
