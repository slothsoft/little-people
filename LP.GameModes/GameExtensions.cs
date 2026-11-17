namespace LP.GameModes;

public static class GameExtensions {
    public static void Update<TBoard>(this IGame<TBoard> game, float timePassedInSecs) where TBoard : IBoard {
        game.UpdateAsync(timePassedInSecs).Wait();
    }
}