using Godot;

namespace LP.GodotGame.GameVisuals;

public partial class MouseModeController : Node
{
	private IMouseMode _activeMode = IMouseMode.Empty;
	private IGameContext _gameContext = null!;
	
	public void Initialize(IGameContext gameContext)
	{
		_gameContext = gameContext;
	}
	
	public void SwitchMode(IMouseMode newMode)
	{
		_activeMode.Deactivate();
		_activeMode = newMode;
		_activeMode.Activate();
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton)
		{
			if (mouseButton.ButtonIndex == MouseButton.Right && mouseButton.Pressed)
			{
				SwitchModeToEmptyIfNecessary();
				return;
			}
		}
		
		_activeMode.HandleInput(@event);
	}

	private void SwitchModeToEmptyIfNecessary()
	{
		if (_activeMode != IMouseMode.Empty)
		{
			_gameContext.Services.GetSingleton<Audio.AudioController>().PlaySfx(Audio.AudioController.SfxBack);
			SwitchMode(IMouseMode.Empty);
		}
	}
}
