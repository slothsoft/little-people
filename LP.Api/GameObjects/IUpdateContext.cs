namespace LP;

public interface IUpdateContext {
    IPlayer Player { get; }
    IEnumerable<IConstruction> GameObjects { get; }
    
    // configs set by the game itself
    bool AllowPeopsMerge { get; }
}