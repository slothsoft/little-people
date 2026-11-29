using Godot;

namespace LP.GodotGame.Common.Hud;

public partial class AudioController : Node
{
	private AudioStreamPlayer2D _sfxPlayer = null!;
	
	public override void _Ready()
	{
		_sfxPlayer = GetNode<AudioStreamPlayer2D>("SfxPlayer");
	}

	public void PlaySfx(string sfx)
	{
		PlaySfx(GD.Load<AudioStream>(sfx));
	}
	
	public void PlaySfx(AudioStream sfx)
	{
		_sfxPlayer.Stream = sfx;
		_sfxPlayer.Play();
	}
}
