using Godot;
using LP.GodotGame.Utils;

namespace LP.GodotGame.Common.Animations.Impl;

/// <summary>
/// Small Z letters are floating upwards while sleeping.
/// </summary>
[Tool]
public class SleepingAnimation : IAnimation
{
    private readonly ParticleProcessMaterial _material = new()
    {
        Direction = new Vector3(0, -1, 0),

        InitialVelocityMin = 5.0f,
        InitialVelocityMax = 9.0f,
        Spread = 12,

        Gravity = new Vector3(0, -1, 0),

        ScaleMin = 0.7f,
        ScaleMax = 1.0f,

        EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere,
        EmissionSphereRadius = 3.0f,
    };

    private Texture2D? _texture;

    public SleepingAnimation()
    {
        _texture = CreateUpdatedTexture(Color);
    }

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
        color ??= Colors.AliceBlue;

        const int size = 16;
        const int thickness = 2;

        var image = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        image.Fill(Colors.Transparent);

        // Top horizontal
        image.FillRect(new Rect2I(2, 2, 12, thickness), color.Value);

        // Diagonal
        for (var i = 0; i < 12; i++)
        {
            image.SetPixel(13 - i, 2 + i, color.Value);
            image.SetPixel(13 - i, 3 + i, color.Value);
        }

        // Bottom horizontal
        image.FillRect(new Rect2I(2, 12, 12, thickness), color.Value);

        return ImageTexture.CreateFromImage(image);
    }

    public void Start(IAnimationViewContext context)
    {
        var particles = context.Particles;
        particles.Position = Position ?? Vector2.Zero;

        particles.Amount = 4;
        particles.Lifetime = 2.0f;
        particles.Explosiveness = 0.0f;
        particles.ProcessMaterial = _material;
        particles.Texture = _texture;
        particles.Emitting = true;

        // play sound
        var audioPlayer = context.AudioPlayer;

        var audioStream = GD.Load<AudioStreamMP3>(AudioFiles.SfxSnoring);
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