using Godot;
using LP.GodotGame.Common.Hud;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;
using MouseModeController = LP.GodotGame.Common.Controllers.MouseModeController;
using NotificationController = LP.GodotGame.Common.Controllers.NotificationController;

namespace LP.GodotGame.GameVisuals;

public partial class ActionController : Node
{
	[Export] public AudioStream BackSound { get; set; } = null!;
	[Export] public AudioStream ErrorSound { get; set; } = null!;

	public static readonly Color ColorError =  Color.FromHtml("#EF4444");
	public static readonly Color ColorWarning = Color.FromHtml("#F59E0B");
	public static readonly Color ColorSuccess = Color.FromHtml("#22C55E");
	public static readonly Color ColorNormal = Color.FromHtml("#FFFFFF");
	
	public AudioController AudioController { get; private set; } = null!;
	public MouseModeController MouseModeController { get; private set; } = null!;
	public NotificationController NotificationController { get; private set; } = null!;
	
	public override void _Ready()
	{
		AudioController = GetNode<AudioController>("AudioController");
		NotificationController = GetNode<NotificationController>("NotificationController");
		
		MouseModeController = GetNode<MouseModeController>("MouseModeController");
		MouseModeController.OnSwitchToEmpty += _ => AudioController.PlaySfx(BackSound);
	}

	public void ShowError(PlacementResult.InvalidReason invalidReason)
	{
		AudioController.PlaySfx(ErrorSound);	
		NotificationController.ShowNotification(TranslationServer.Translate("ERROR_" + nameof(PlacementResult.InvalidReason) + '_' + invalidReason), color: ColorError);
	}
	
	public void ShowMessage(string message)
	{
		NotificationController.ShowNotification(message, color: ColorNormal);
	}
}
