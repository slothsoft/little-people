using Godot;

namespace LP.GodotGame.Common.Animations;

public record AnimationViewContext(
    AnimatedSprite2D Body, 
    AnimationPlayer BodyAnimationPlayer, 
    AnimatedSprite2D Overlay, 
    AnimationPlayer OverlayAnimationPlayer, 
    GpuParticles2D Particles,
    AudioStreamPlayer2D AudioPlayer) : IAnimationViewContext;