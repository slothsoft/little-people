namespace LP;

/// <summary>
/// Everything a game needs, no matter the actual game mode.
/// </summary>
public interface IGame {
    IBoard BaseBoard { get; }
    IPlayer Player { get; }
    IGameContext GameContext { get; }
    IGameSettings GameSettings { get; }
    
    PlacementResult CanPlaceAt(IPosition position, ConstructionDescriptor descriptor);
    void PlaceAt(IPosition position, ConstructionDescriptor descriptor);
    void DemolishConstruction(IConstruction construction);
    
    Task UpdateAsync(float timePassedInSecs);
}

public interface IGame<out TBoard> : IGame where TBoard : IBoard {
    TBoard Board { get; }
}