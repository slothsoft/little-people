using Godot;

namespace LP.GodotGame.Common.Animations;

public interface IAnimationViewContext {
    AnimatedSprite2D Body { get; } 
    AnimationPlayer BodyAnimationPlayer { get; }  
    AnimatedSprite2D Overlay { get; }  
    AnimationPlayer OverlayAnimationPlayer { get; }  
    GpuParticles2D Particles { get; } 
    AudioStreamPlayer2D AudioPlayer { get; } 
}