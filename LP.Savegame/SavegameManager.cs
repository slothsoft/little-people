using System.Text;
using LP.Savegame.Json;
using Newtonsoft.Json;

namespace LP.Savegame;

internal class SavegameManager : IGameSaver, IGameLoader {
    public static bool WriteIndented = false;

    public Stream Save(IGameContext context, Savegame savegame) {
        var json = JsonConvert.SerializeObject(savegame, CreateJsonSettings(context));
        return new MemoryStream(Encoding.UTF8.GetBytes(json ?? ""));
    }

    private JsonSerializerSettings CreateJsonSettings(IGameContext context) {
        var constructionDescriptors = context.Constructions.FindAll().ToArray();

        var options = new JsonSerializerSettings {
            Formatting = WriteIndented ? Formatting.Indented : Formatting.None,
            ReferenceResolver = new IdReferenceResolver(),
            ReferenceResolverProvider = () => new IdReferenceResolver(),
            ContractResolver = new AddTypeContractResolver(constructionDescriptors),
            PreserveReferencesHandling = PreserveReferencesHandling.Objects,
        };

        options.Converters.Add(new PeopJsonConverter());
        options.Converters.Add(new ResourceJsonConverter());
        options.Converters.Add(new StorageJsonConverter<IPeop>());
        options.Converters.Add(new StorageJsonConverter<IResource>());
        options.Converters.Add(new ConstructionsReadConverter(constructionDescriptors));

        return options;
    }

    public Savegame Load(IGameContext context, Stream input) {
        using var reader = new StreamReader(input);
        return (Savegame?) JsonSerializer.Create(CreateJsonSettings(context)).Deserialize(reader, typeof(Savegame)) ?? new Savegame();
    }
}