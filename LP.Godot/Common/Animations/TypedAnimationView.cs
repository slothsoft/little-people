using Godot;
using LP.GodotGame.Utils;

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

    private readonly FallbackResolver<TKey, IAnimation> _animations = new();
    public IDictionary<TKey, TKey> Fallbacks => _animations.Fallbacks;
    private IAnimation? _lastAnimation;

    public override void _Ready()
    {
        Body = GetNode<AnimatedSprite2D>("%Body");
        _bodyAnimationPlayer = GetNode<AnimationPlayer>("%BodyAnimationPlayer");
        _overlay = GetNode<AnimatedSprite2D>("%Overlay");
        _overlayAnimationPlayer = GetNode<AnimationPlayer>("%OverlayAnimationPlayer");
        _particles = GetNode<GpuParticles2D>("%Particles");
    }

    public void Initialize(ICollection<KeyValuePair<TKey, IAnimation>> animations)
    {
        foreach (var keyValuePair in animations)
        {
            Initialize(keyValuePair.Key, keyValuePair.Value);
        }
    }

    public void Initialize(TKey key, IAnimation animation)
    {
        _animations.Add(key, animation);
    }

    public void PlayAnimation(TKey animationKey)
    {
        _lastAnimation?.Stop(CreateAnimationContext());
        _lastAnimation = _animations[animationKey];
        _lastAnimation?.Start(CreateAnimationContext());
    }

    private IAnimationViewContext CreateAnimationContext()
    {
        return new AnimationViewContext(
            Body,
            _bodyAnimationPlayer,
            _overlay,
            _overlayAnimationPlayer,
            _particles);
    }
}