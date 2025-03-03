namespace LP;

public static class GameObjectUtils {
    public static void Update(this IGameObject gameObject, long timePassedInMs) {
        gameObject.UpdateAsync(timePassedInMs).Wait();
    }

    public static async Task UpdateAllAsync(this IEnumerable<IGameObject> gameObjects, long timePassedInMs) {
        foreach (var gameObject in gameObjects) {
            await gameObject.UpdateAsync(timePassedInMs);
        }
    }

    public static void UpdateAll(this IEnumerable<IGameObject> gameObjects, long timePassedInMs) {
        foreach (var gameObject in gameObjects) {
            gameObject.Update(timePassedInMs);
        }
    }
}