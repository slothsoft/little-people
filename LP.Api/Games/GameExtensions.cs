namespace LP;

public static class GameExtensions {
    public static void Update(this IGame game, float timePassedInSecs) {
        game.UpdateAsync(timePassedInSecs).Wait();
    }
}