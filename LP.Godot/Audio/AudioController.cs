using Godot;

namespace LP.GodotGame.Audio;

public partial class AudioController : Node
{
	public const string SfxClick = "res://Assets/SoundEffects/click.mp3";
	public const string SfxBack = "res://Assets/SoundEffects/back.mp3";
	public const string SfxError = "res://Assets/SoundEffects/error.mp3";
	
	private AudioStreamPlayer2D _sfxPlayer = null!;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_sfxPlayer = GetNode<AudioStreamPlayer2D>("SfxPlayer");
	}

	public void PlaySfx(string sfx)
	{
		var sound = GD.Load<AudioStream>(sfx);
		_sfxPlayer.Stream = sound;
		_sfxPlayer.Play();
	}
}
