using Godot;
using LP.GodotGame.Common.Animations;

namespace LP.GodotGame.PeopVisuals.Animations;

/// <summary>
/// Shows a single texture instead of an entire frame by frame animation.
/// </summary>
public class BlinkAnimationTexture : IAnimationTexture
{
    private readonly Texture2D _texture;
    private readonly Texture2D _blinkTexture;
    private readonly Rect2? _region;
    
    public BlinkAnimationTexture(Texture2D texture, Texture2D blinkTexture, Rect2? region = null)
    {
        Id = "blink_texture_" + (region == null ? string.Empty : (region + "_")) + texture.ResourceSceneUniqueId;
        _texture = texture;
        _blinkTexture = blinkTexture;
        _region = region;
    }
    
    public string Id { get; }
    
    public void ApplyTo(SpriteFrames frames)
    {
        frames.AddAnimation(Id);
        for (var i = 0; i < 7; i++)
        {
            frames.AddFrame(Id, CreateTexture(_texture, _region));
        }
        frames.AddFrame(Id, CreateTexture(_blinkTexture, _region));
    }
    
    private static Texture2D CreateTexture(Texture2D texture, Rect2? region)
    {
        if (region == null)
        {
            return texture;
        }
        var atlas = new AtlasTexture
        {
            Atlas = texture,
            Region = region.Value,
        };
        return atlas;
    }
}