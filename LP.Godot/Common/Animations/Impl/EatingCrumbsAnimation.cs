using Godot;
using LP.GodotGame.Utils;

namespace LP.GodotGame.Common.Animations.Impl;

/// <summary>
/// So it looks like crumbs are falling down from the mouth while eating.
/// </summary>
[Tool]
public class EatingCrumbsAnimation : IAnimation
{
    private readonly ParticleProcessMaterial _material = new()
    {
        Direction = new Vector3(0, 1, 0),

        InitialVelocityMin = 10.0f,
        InitialVelocityMax = 20.0f,
        Spread = 180,

        ScaleMin = 4.0f,
        ScaleMax = 4.0f
    };
    private Texture2D? _texture;

    public Color? Color
    {
        get;
        set
        {
            field = value;
            _texture = CreateUpdatedTexture(value);
        }
    }
    public Vector2? Position { get; set; }
    
    private static Texture2D? CreateUpdatedTexture(Color? color)
    {
        if (color is null)
        {
            return null;
        }
        var image = Image.CreateEmpty(1, 1, false, Image.Format.Rgba8);
        image.Fill(color.Value);
        return ImageTexture.CreateFromImage(image);
    }
    
    public void Start(IAnimationViewContext context)
    {
        var particles = context.Particles;
        particles.Position = Position ?? Vector2.Zero;
        
        particles.Amount = 6;
        particles.Lifetime = 0.6;
        particles.Explosiveness = 0.9f;
        particles.CollisionBaseSize = 10.0f;
        particles.ProcessMaterial = _material;
        particles.Texture = _texture;
        particles.Emitting = true;
        
        // play sound
        var audioPlayer = context.AudioPlayer;
        
        var audioStream = GD.Load<AudioStreamMP3>(AudioFiles.SfxEating);
        audioStream.Loop = true;
        
        audioPlayer.Stream = audioStream;
        audioPlayer.PitchScale = 2.0f;
        audioPlayer.Play();
    }

    public void Stop(IAnimationViewContext context)
    {
        context.AudioPlayer.Stop();
        context.Particles.Emitting = false;
    }
}