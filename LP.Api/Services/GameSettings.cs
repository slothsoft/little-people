namespace LP;

public class GameSettings : IGameSettings
{
    public bool AllowPeopsMerge { get; init; } = true;
    public bool ResourcesAreGameObjects { get; init; } = false;
}