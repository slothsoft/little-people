namespace LP.Savegame;

public interface IGameSaver {
    Stream Save(IGameContext context, Savegame savegame);
}