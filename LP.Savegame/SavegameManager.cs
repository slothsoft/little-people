using System.Text.Json;

namespace LP.Savegame;

internal class SavegameManager : IGameSaver, IGameLoader {

    public static JsonSerializerOptions? Options;

    public Stream Save(IGameContext context, Savegame savegame) {
        var jsonSavegame = new JsonSavegame {
            GameObjects = savegame.GameObjects
                .Select(o => context.Constructions.GetByType(o.GetType()).Mapper.ToMap(o))
                .Select(d => new Dictionary<string, object>(d))
                .ToList(),
        };

        var result = new MemoryStream();
        JsonSerializer.Serialize(result, jsonSavegame, GetOrInitJsonOptions(context));
        result.Position = 0;
        return result;
    }

    private JsonSerializerOptions GetOrInitJsonOptions(IGameContext context) {
        if (Options != null) return Options;

        Options = new JsonSerializerOptions();
        Options.Converters.Add(new PeopJsonConverter());
        Options.Converters.Add(new ResourceJsonConverter());
        return Options;
    }


    public Savegame Load(IGameContext context, Stream input) {
        throw new NotImplementedException();
    }
}