namespace LP;

public static class UpdateContextUtils {
    public static async Task UpdateGameObjectsFollowingAsync(this IUpdateContext context, IConstruction origin) {
        var followingGameObjects = context.FetchGameObjectsFollowing(origin).ToList();
        foreach (var followingGameObject in followingGameObjects) {
            await followingGameObject.UpdateSelfAsync(context, 0L);
        }
    }
}