using Godot;

namespace LP.GodotGame.Common.Controllers;

public partial class MouseModeController : Node
{
	public IMouseMode DefaultMouseMode
	{
		get;
		set
		{
			var defaultMode = _activeMode == field;
			field = value;
			if (defaultMode)
			{
				SwitchMode(value);
			}
		}
	} = IMouseMode.Empty;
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
				if (SwitchModeToEmptyIfNecessary())
				{
					return;
				}
			}
		}
		
		_activeMode.HandleInput(@event);
	}

	private bool SwitchModeToEmptyIfNecessary()
	{
		if (_activeMode == DefaultMouseMode) return false;
		OnSwitchToEmpty?.Invoke(this);
		SwitchMode(DefaultMouseMode);
		return true;

	}
}
