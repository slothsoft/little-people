using Godot;

namespace LP.GodotGame.Common.Animations.Impl;

/// <summary>
/// Shows a single texture and nothing more.
/// </summary>
public class SingleTextureAnimation : IAnimation
{
    private readonly string _id;
    private readonly SpriteFrames _spriteFrames;
    
    public SingleTextureAnimation(Texture2D texture, Rect2? region = null)
    {
        _id = "single_texture_" + texture.ResourceSceneUniqueId;
        
        _spriteFrames = new SpriteFrames();
        _spriteFrames.AddAnimation(_id);
        _spriteFrames.AddFrame(_id, CreateTexture(texture, region));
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

    public void Start(IAnimationViewContext context)
    {
        context.Body.SpriteFrames = _spriteFrames;
        context.Body.Animation = _id;
        context.Body.Play();
    }

    public void Stop(IAnimationViewContext context)
    {
        context.Body.Stop();
    }
}