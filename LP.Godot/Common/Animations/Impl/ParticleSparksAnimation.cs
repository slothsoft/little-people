using Godot;

namespace LP.GodotGame.Common.Animations.Impl;


/// <summary>
/// Sparks to the top while gravity pulls down.
/// </summary>
[Tool]
public class ParticleSparksAnimation : IAnimation
{
    private readonly ParticleProcessMaterial _material = new()
    {
        Direction = new Vector3(0, -1, 0),

        InitialVelocityMin = 40.0f,
        InitialVelocityMax = 80.0f,

        Gravity = new Vector3(0, 100, 0),

        ScaleMin = 3.0f,
        ScaleMax = 5.0f
    };
    private Texture2D _texture;

    public ParticleSparksAnimation()
    {
        _texture = CreateUpdatedTexture(Color);
    }
    
    public Color Color
    {
        get;
        set
        {
            field = value;
            _texture = CreateUpdatedTexture(value);
        }
    } = Colors.DeepPink;
    
    private static Texture2D CreateUpdatedTexture(Color color)
    {
        var image = Image.CreateEmpty(1, 1, false, Image.Format.Rgba8);
        image.Fill(color);
        return ImageTexture.CreateFromImage(image);
    }
    
    public void Start(IAnimationViewContext context)
    {
        var particles = context.Particles;
        particles.Amount = 6;
        particles.Lifetime = 0.6;
        particles.Explosiveness = 0.2f;
        particles.CollisionBaseSize = 10.0f;
        particles.ProcessMaterial = _material;
        particles.Texture = _texture;
        particles.Emitting = true;
    }

    public void Stop(IAnimationViewContext context)
    {
        context.Particles.Emitting = false;
    }
}