namespace LP.GameModes;

/// <summary>
/// Everything a game needs, no matter the actual game mode.
/// </summary>
public interface IGame<out TBoard> where TBoard : IBoard {

    TBoard Board { get; }

    IPlayer Player { get; }
    
    IGameContext GameContext { get; }

    Task UpdateAsync(float timePassedInSecs);
}