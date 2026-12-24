using Godot;

namespace LP.GodotGame.Common.Animations;

public interface IAnimationTexture
{
    string Id { get; }
    void ApplyTo(SpriteFrames frames);
}