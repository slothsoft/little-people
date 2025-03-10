using System.Text.Json;

namespace LP.Savegame;

public static class SavegameManagerUtils
{
    public static ICollection<IConstruction> SaveAndLoadFromMemory<TManager>(this TManager manager, ICollection<IConstruction> gameObjects)
        where TManager: IGameSaver, IGameLoader
    {
        string json = JsonSerializer.Serialize(gameObjects);
        Console.WriteLine(json);
        return gameObjects;
    }

    public static ICollection<IConstruction> SaveAndLoadFromMemory(this ICollection<IConstruction> gameObjects)
        => new SavegameManager().SaveAndLoadFromMemory(gameObjects);
    
    public static ICollection<IConstruction> SaveAndLoadFromFile<TManager>(ICollection<IConstruction> gameObjects)
        where TManager: IGameSaver, IGameLoader
    {
        return gameObjects;
    }
    
}