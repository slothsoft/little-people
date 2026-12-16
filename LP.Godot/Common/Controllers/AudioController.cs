using Godot;

namespace LP.GodotGame.Common.Controllers;

[Tool]
public partial class AudioController : Node
{
	private AudioStreamPlayer2D _sfxPlayer = null!;
	
	public override void _Ready()
	{
		_sfxPlayer = GetNode<AudioStreamPlayer2D>("SfxPlayer");
	}

	public void PlaySfx(string sfx, float pitchScale = 1.0f)
	{
		PlaySfx(GD.Load<AudioStream>(sfx), pitchScale);
	}
	
	public void PlaySfx(AudioStream sfx, float pitchScale = 1.0f)
	{
		_sfxPlayer.Stream = sfx;
		_sfxPlayer.PitchScale = pitchScale;
		_sfxPlayer.Play();
	}
}
