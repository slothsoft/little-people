using Godot;

namespace LP.GodotGame.Common.Animations.Impl;


/// <summary>
/// Sparks to the top while gravity pulls down.
/// </summary>
[Tool]
public class ParticleSparksAnimation : IAnimation
{
    private GpuParticles2D _particles = null!;
    private readonly ParticleProcessMaterial _material = new()
    {
        Direction = new Vector3(0, -1, 0),

        InitialVelocityMin = 40.0f,
        InitialVelocityMax = 80.0f,

        Gravity = new Vector3(0, 100, 0),

        ScaleMin = 3.0f,
        ScaleMax = 5.0f
    };

    public Color Color { get; set; } = Colors.DeepPink;
    
    public void Initialize(AnimationViewContext context)
    {
        _particles = context.Particles;
        _particles.Amount = 6;
        _particles.Lifetime = 0.6;
        _particles.Explosiveness = 0.2f;
        _particles.CollisionBaseSize = 10.0f;
        _particles.ProcessMaterial = _material;
        
        var image = Image.CreateEmpty(1, 1, false, Image.Format.Rgba8);
        image.Fill(Color);
        _particles.Texture = ImageTexture.CreateFromImage(image);
    }

    public void Start()
    {
        _particles.Emitting = true;
    }

    public void Stop()
    {
        _particles.Emitting = false;
    }
}