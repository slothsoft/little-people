using System.Text;
using LP.Utils;

namespace LP.Savegame;

public static class SavegameExtensions {
    public static Savegame SaveAndLoadFromMemory<TManager>(this TManager manager, IGameContext gameContext, Savegame savegame)
        where TManager : IGameSaver, IGameLoader {
        // save
        using var saveStream = manager.Save(gameContext, savegame);
        using var reader = new StreamReader(saveStream, Encoding.UTF8);
        var json = reader.ReadToEnd();
        Loggers.Instance.Info(json);

        // load
        using var loadStream = new MemoryStream();
        using var writer = new StreamWriter(loadStream);
        writer.Write(json);
        writer.Flush();
        loadStream.Position = 0;
        return manager.Load(gameContext, loadStream);
    }
}