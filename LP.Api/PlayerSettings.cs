namespace LP;

public record PlayerSettings : IPlayerSettings
{
    public bool Sandbox { get; set; } = true;
}