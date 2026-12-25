using System.Drawing;
using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common;
using LP.GodotGame.Common.Controllers;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.Utils;
using LP.Peops;
using LP.Utils;
using Color = Godot.Color;

namespace LP.GodotGame.PeopVisuals;

[Tool]
public partial class PeopView : FallableView
{
	private static readonly Random Random = new();
	
	private PeopAnimationView _sprite = null!;
	public IPeop? Peop { get; private set; }

	private ILogger _logger = new GodotLogger();
	private string? _lastState;

	public override void __Ready()
	{
		_sprite = GetNode<PeopAnimationView>("Sprite");
		
		InputPickable = true;
	}
	
	public void Initialize(IGameContext gameContext, IPeop peop)
	{
		_logger = gameContext.Logger.OfType<PeopView>();
		Peop = peop;
		
		// this is not the correct place to set these values, but it'll do for now
		var visual = gameContext.GetService<PeopVisualManager>().FindOrDefault(peop.TypeId);
		var bodyColor = peop.GetOrCreateColorProperty(PeopVisual.PropertyBodyColor, CreateRandomBodyColor);
		var tileIndex = peop.GetOrCreateIntProperty(PeopVisual.PropertyTileIndex,() => Random.Shared.Next(visual.TileCount));
		peop.GetOrCreateProperty(PeopVisual.PropertyName,() => NameGenerator.BirbInstance.GenerateName());
		
		var displaySize = BoardView.PeopDisplaySize.ToVector2();
		_sprite.Initialize(visual, bodyColor, tileIndex);
		visual.Physics.ApplyTo(this, displaySize);
		
		OnStartDragging += _ => gameContext?.GetService<AudioController>().PlaySfx(AudioFiles.SfxTwe);
		OnStopDragging += _ =>gameContext?.GetService<AudioController>().PlaySfx(AudioFiles.SfxEet);
	}
	
	private static Color CreateRandomBodyColor()
	{
		var hue = (float) Random.NextDouble();
		var saturation = 0.65f + (float)Random.NextDouble() * 0.25f;
		var value = 0.75f + (float)Random.NextDouble() * 0.2f;
		return Color.FromHsv(hue, saturation, value);
	}

	public override void __Process(double delta)
	{
		if (!Static)
		{
			if (_lastState != null)
			{
				// we only show animations while static
				PlayOrStopAnimationForState(null);
				_lastState = null;
			}
			return;
		} 
		
		var currentState = (Peop as IHasState)?.CurrentState;
		if (currentState != _lastState)
		{
			PlayOrStopAnimationForState(currentState);
			_lastState = currentState;
			// _logger.Info($"Peop {Peop?.GetProperty(PeopVisual.PropertyName)} changed state to {_lastState}");
			// _logger.Info($"    hunger: {(Peop as ICanEat)?.Hunger}");
			// _logger.Info($"    suffocation: {(Peop as ICanBreathe)?.Suffocation}");
			// _logger.Info($"    fatigue: {(Peop as ICanSleep)?.Fatigue}");
		}
	}

	private void PlayOrStopAnimationForState(string? currentState)
	{
		if (currentState == null)
		{
			_sprite.PlayAnimation(PeopAnimationView.Type.Default);
			return;
		}
		PlayAnimationForState(currentState);
	}

	private void PlayAnimationForState(string currentState)
	{
		switch (currentState)
		{
			case ICanEat.DefaultState:
			{
				_sprite.PlayAnimation(PeopAnimationView.Type.Eating);
				break;
			}
			case ICanSleep.DefaultState:
			{
				_sprite.PlayAnimation(PeopAnimationView.Type.Sleeping);
				break;
			}
			case PeopSimulator.StateWorking:
			{
				_sprite.PlayAnimation(PeopAnimationView.Type.Working);
				break;
			}
			default:
			{
				_logger.Error("Unknown state: " + currentState);
				_sprite.PlayAnimation(PeopAnimationView.Type.Default);
				break;
			}
		}
	}
}
