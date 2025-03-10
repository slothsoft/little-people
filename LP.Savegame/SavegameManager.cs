using System.Text.Json;

namespace LP.Savegame;

internal class SavegameManager : IGameSaver, IGameLoader
{
    public Stream Save(ICollection<IConstruction> gameObjects)
    {
        string json = JsonSerializer.Serialize(gameObjects);
        Console.WriteLine(json);
        throw new NotImplementedException();
    }

    public void Load(ICollection<IConstruction> gameObjects, Stream input)
    {
        throw new NotImplementedException();
    }
}