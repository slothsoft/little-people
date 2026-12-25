using Godot;
using LP.GodotGame.Utils;
using LP.Utils;

namespace LP.GodotGame.Common.Animations;

[Tool]
public abstract partial class AnimationView<TKey> : Node2D
	where TKey : notnull
{
	protected AnimatedSprite2D Body = null!;
	private AnimationPlayer _bodyAnimationPlayer = null!;
	private AnimatedSprite2D _overlay = null!;
	private AnimationPlayer _overlayAnimationPlayer = null!;
	private GpuParticles2D _particles = null!;
	private AudioStreamPlayer2D _audioPlayer = null!;

	private readonly FallbackResolver<TKey, IAnimation> _animations;
	private readonly FallbackResolver<TKey, IAnimationTexture> _textures;
	public IDictionary<TKey, TKey> Fallbacks => _animations.Fallbacks;
	
	private IAnimation? _lastAnimation;

	public AnimationView()
	{
		_animations = new();
		_textures = new() { Fallbacks = _animations.Fallbacks};
	}
	
	[Export]
	public bool ShowAnimationInEditor { get; set; }
	
	public override void _Ready()
	{
		Body = GetNode<AnimatedSprite2D>("%Body");
		_bodyAnimationPlayer = GetNode<AnimationPlayer>("%BodyAnimationPlayer");
		_overlay = GetNode<AnimatedSprite2D>("%Overlay");
		_overlayAnimationPlayer = GetNode<AnimationPlayer>("%OverlayAnimationPlayer");
		_particles = GetNode<GpuParticles2D>("%Particles");
		_audioPlayer = GetNode<AudioStreamPlayer2D>("%AudioPlayer");
	}

	public void Initialize(ICollection<KeyValuePair<TKey, IAnimation>> animations, ICollection<KeyValuePair<TKey, IAnimationTexture>> textures)
	{
		_animations.AddRange(animations);
		_textures.AddRange(textures);

		var spriteFrames = Body.SpriteFrames ?? new SpriteFrames();
		foreach (var (_, texture) in textures)
		{
			texture.ApplyTo(spriteFrames);
		}
		Body.SpriteFrames = spriteFrames;
	}

	public void PlayAnimation(TKey animationKey)
	{
		Body.Stop();
		_lastAnimation?.Stop(CreateAnimationContext());
		
		Body.Animation = _textures[animationKey].Id;
		Body.Play();
		_lastAnimation = _animations[animationKey];
		
		if (!Engine.IsEditorHint() || ShowAnimationInEditor)
		{
			_lastAnimation?.Start(CreateAnimationContext());
		}
	}

	private IAnimationViewContext CreateAnimationContext()
	{
		return new AnimationViewContext(
			Body,
			_bodyAnimationPlayer,
			_overlay,
			_overlayAnimationPlayer,
			_particles,
			_audioPlayer);
	}
}
