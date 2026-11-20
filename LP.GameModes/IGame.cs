namespace LP.GameModes;


/// <summary>
/// Everything a game needs, no matter the actual game mode.
/// </summary>
public interface IGame {
    IBoard BaseBoard { get; }
    IPlayer Player { get; }
    IGameContext GameContext { get; }
    
    ConstructionPlacement CanPlaceAt(WorldPosition position, ConstructionDescriptor descriptor);
    void PlaceAt(IPosition position, ConstructionDescriptor descriptor);
    
    Task UpdateAsync(float timePassedInSecs);
}

public interface IGame<out TBoard, in TPosition> : IGame where TBoard : IBoard<TPosition> {
    TBoard Board { get; }
}