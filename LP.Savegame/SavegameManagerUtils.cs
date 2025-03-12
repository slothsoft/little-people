namespace LP.Savegame;

public static class SavegameManagerUtils {
    public static Savegame SaveAndLoadFromMemory(this IGameContext gameContext, Savegame savegame) {
        return new SavegameManager().SaveAndLoadFromMemory(gameContext, savegame);
    }
}