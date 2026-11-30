using Godot;

namespace LP.GodotGame.Common;

/// <summary>
/// A view that represents an object that falls due through gravity and can automatically provide events for this.
/// </summary>
public partial class FallableView : RigidBody2D
{    
	public event Action<FallableView, double>? OnProcess;
	public event Action<FallableView>? OnDestroy;
	
	public override void _Process(double delta)
	{
		OnProcess?.Invoke(this, delta);
	}
	
	public void Destroy()
	{
		if (IsQueuedForDeletion())
			return;

		OnDestroy?.Invoke(this);
		QueueFree();
	}
}
