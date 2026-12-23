using Godot;
using LP.GodotGame.Common.Animations;
using LP.GodotGame.Common.Animations.Impl;
using LP.GodotGame.Utils;

[Tool]
public partial class AnimationView : Node2D
{
	private AnimatedSprite2D _body = null!;
	private AnimationPlayer _bodyAnimationPlayer = null!;
	private AnimatedSprite2D _overlay = null!;
	private AnimationPlayer _overlayAnimationPlayer = null!;
	private GpuParticles2D _particles = null!;
	
	private FallbackResolver<IAnimation> _animations = new();
	public IDictionary<string, string> Fallbacks => _animations.Fallbacks;
	private IAnimation? _lastAnimation = null;
	
	public override void _Ready()
	{
		_body = GetNode<AnimatedSprite2D>("%Body");
		_bodyAnimationPlayer = GetNode<AnimationPlayer>("%BodyAnimationPlayer");
		_overlay = GetNode<AnimatedSprite2D>("%Overlay");
		_overlayAnimationPlayer = GetNode<AnimationPlayer>("%OverlayAnimationPlayer");
		_particles = GetNode<GpuParticles2D>("%Particles");
	}

	public void Register(string key, IAnimation animation)
	{
		animation.Initialize(new AnimationViewContext(_body, _bodyAnimationPlayer, _overlay, _overlayAnimationPlayer, _particles));		
		_animations.Add(key, animation);
	}  
	
	public void PlayAnimation(string animationKey)
	{
		_lastAnimation?.Stop();
		_lastAnimation = _animations[animationKey];
		_lastAnimation?.Start();
	}  

	public override void _Process(double delta)
	{
		var animation = new ParticleSparksAnimation();
		animation.Initialize(new AnimationViewContext(_body, _bodyAnimationPlayer, _overlay, _overlayAnimationPlayer, _particles));		
		animation.Start();
	}
}
