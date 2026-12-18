using Godot;

namespace LP.GodotGame.Common.Controllers;

[Tool]
public partial class NotificationController : CanvasLayer
{
	private Control _notifications = null!;

	public override void _Ready()
	{
		_notifications = GetNode<Control>("Notifications");
	}

	public void ShowNotification(string message, Vector2? globalPosition = null, Color? color = null)
	{
		var usedPosition = globalPosition ?? _notifications.GetGlobalMousePosition();
		usedPosition.Y -= 20;
		
		var settings = new LabelSettings
		{
			FontColor = color ?? Colors.White,
			OutlineColor = Colors.Black,
			OutlineSize = 4
		};
		var label = new Label
		{
			Text = message,
			Position = usedPosition,
			LabelSettings = settings,
		};

		_notifications.AddChild(label);
		label.AddThemeColorOverride("font_color", color ?? Colors.White);

		var tween = CreateTween();
		tween.TweenProperty(label, "position:y", usedPosition.Y - 40, 1.5);
		tween.TweenProperty(label, "modulate:a", 0.0f, 1.5);
		tween.Chain().TweenCallback(Callable.From(label.QueueFree));
	}
}
