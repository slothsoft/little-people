namespace LP;

/// <summary>
/// Some various settings that games set to change how it works in the GUI. 
/// </summary>
public interface IGameSettings
{
    bool AllowPeopsMerge { get; }
    bool ResourcesAreGameObjects { get; }
    
    bool Sandbox { get; set; }
}