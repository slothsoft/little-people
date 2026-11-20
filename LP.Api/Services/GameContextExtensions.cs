namespace LP;

public static class GameContextExtensions
{
    public static TType GetService<TType>(this IGameContext gameContext)
    {
        return gameContext.Services.GetSingleton<TType>();
    }
}