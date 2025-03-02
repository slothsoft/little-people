namespace LP;

public static class GameObjectUtils {
    public static void Update(this IGameObject gameObject, long timePassedInMs) => gameObject.UpdateAsync(timePassedInMs).Wait();
}