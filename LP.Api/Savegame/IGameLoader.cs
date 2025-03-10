namespace LP.Savegame;

public interface IGameLoader
{
    void Load(ICollection<IConstruction> gameObjects, Stream input);
}