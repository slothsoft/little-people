namespace LP.Savegame;

public interface IGameLoader {
    Savegame Load(IGameContext context, Stream input);
}