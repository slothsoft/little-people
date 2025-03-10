namespace LP.Savegame;

public interface IGameSaver
{
    Stream Save(ICollection<IConstruction> gameObjects);
}