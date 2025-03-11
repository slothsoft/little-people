using System.Text;

namespace LP.Savegame;

public static class SavegameManagerUtils {
    public static Savegame SaveAndLoadFromMemory(this IGameContext gameContext, Savegame savegame) {
        return new SavegameManager().SaveAndLoadFromMemory(gameContext, savegame);
    }

    public static Savegame SaveAndLoadFromMemory<TManager>(this TManager manager, IGameContext gameContext, Savegame savegame)
        where TManager : IGameSaver, IGameLoader {
        var stream = manager.Save(gameContext, savegame);
        stream.Position = 0;
        using (var reader = new StreamReader(stream, Encoding.UTF8)) {
            var json = reader.ReadToEnd();
            Console.WriteLine(json);
        }


        return savegame;
    }
}