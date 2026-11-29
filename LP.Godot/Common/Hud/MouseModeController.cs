using Godot;

namespace LP.GodotGame.Common.Hud;

public partial class MouseModeController : Node
{
	private IMouseMode _activeMode = IMouseMode.Empty;
	
	public event Action<MouseModeController>? OnSwitchToEmpty;
	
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
			OnSwitchToEmpty?.Invoke(this);
			SwitchMode(IMouseMode.Empty);
		}
	}
}
