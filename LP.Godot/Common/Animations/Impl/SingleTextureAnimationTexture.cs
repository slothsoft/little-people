using Godot;

namespace LP.GodotGame.Common.Animations.Impl;

/// <summary>
/// Shows a single texture instead of an entire frame by frame animation.
/// </summary>
public class SingleTextureAnimationTexture : IAnimationTexture
{
    private readonly Texture2D _texture;
    private readonly Rect2? _region;
    
    public SingleTextureAnimationTexture(Texture2D texture, Rect2? region = null)
    {
        Id = "single_texture_" + (region == null ? string.Empty : (region + "_")) + texture.ResourceSceneUniqueId;
        _texture = texture;
        _region = region;
    }
    
    public string Id { get; }
    
    public void ApplyTo(SpriteFrames frames)
    {
        frames.AddAnimation(Id);
        frames.AddFrame(Id, CreateTexture(_texture, _region));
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