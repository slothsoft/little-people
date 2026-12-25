using Godot;

namespace LP.GodotGame.Common;

/// <summary>
/// A view that represents an object that falls due through gravity and can automatically provide events for this.
/// </summary>
public partial class FallableView : RigidBody2D
{    
	// general events to implement
	public event Action<FallableView, double>? OnProcess;
	public event Action<FallableView>? OnDestroy;
	public event Action<FallableView>? OnStartDragging;
	public event Action<FallableView>? OnStopDragging;
	
	// drag and drop functionality 
	
	private bool _dragging;
	private Vector2 _dragOffset;
	private Vector2 _lastMousePosition;
	private Vector2 _dragVelocity;

	public sealed override void _Ready()
	{
		InputEvent += OnInputEvent;
		__Ready();
	}
	
	public virtual void __Ready()
	{
		base._Ready();
	}

	public sealed override void _Process(double delta)
	{
		OnProcess?.Invoke(this, delta);
		__Process(delta);
	}
	
	public virtual void __Process(double delta)
	{
		// override this method instead of _Process()
	}

	
	public void Destroy()
	{
		if (IsQueuedForDeletion())
			return;

		OnDestroy?.Invoke(this);
		QueueFree();
	}
	
	// Drag Functionality

	private void OnInputEvent(Node viewport, InputEvent @event, long shapeIndex)
	{
		if (!InputPickable) return;
		if (@event is not InputEventMouseButton mouseButton) return;
		if (mouseButton.ButtonIndex != MouseButton.Left) return;

		if (mouseButton.Pressed)
		{
			StartDragging();
		}
	}

	public void StartDragging()
	{
		if (_dragging) {
			return;
		}

		_dragging = true;
		Freeze = true;

		_dragOffset = GlobalPosition - GetGlobalMousePosition();
		_lastMousePosition = GetGlobalMousePosition();
		_dragVelocity = Vector2.Zero;
		OnStartDragging?.Invoke(this);
	}

	public sealed override void _PhysicsProcess(double delta)
	{
		if (!_dragging) {
			return;
		}

		var mousePosition = GetGlobalMousePosition();
		GlobalPosition = mousePosition + _dragOffset;
		_dragVelocity = (mousePosition - _lastMousePosition) / (float)delta;
		_lastMousePosition = mousePosition;
	}

	public sealed override void _Input(InputEvent @event)
	{
		if (!_dragging) {
			return;
		}

		if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left && !mouseButton.Pressed)
		{
			StopDragging();
		}
	}

	private void StopDragging()
	{
		_dragging = false;
		Freeze = false;
		LinearVelocity = _dragVelocity;
		OnStopDragging?.Invoke(this);
	}
	
	public void CancelDragging()
	{
		_dragging = false;
		_dragVelocity = Vector2.Zero;
	}
	
	public bool Static
	{
		get;
		set
		{
			if (field == value) return;
 			field = value;
		    if (field)
		    {
			    MakeStatic();
		    }
		    else
		    {
			    MakeDynamic();
		    }
		}
	}

	private void MakeStatic()
	{
		if (_dragging)
		{
			CancelDragging();
		}
		
		LinearVelocity = Vector2.Zero;
		AngularVelocity = 0;
		FreezeMode = FreezeModeEnum.Static;
		Freeze = true;
		CollisionLayer = 0;
	}


	private void MakeDynamic()
	{
		Freeze = false;
	}
}
