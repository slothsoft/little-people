using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using LP.Savegame.Tests.Json;

namespace LP.Savegame;

internal class SavegameManager : IGameSaver, IGameLoader {

    public const string DefaultDiscriminator = "default";
    public static bool WriteIndented = false;

    public Stream Save(IGameContext context, Savegame savegame) {
        var result = new MemoryStream();
        JsonSerializer.Serialize(result, savegame, CreateJsonOptions(context));
        result.Position = 0;
        return result;
    }

    private JsonSerializerOptions CreateJsonOptions(IGameContext context) {
        var options = new JsonSerializerOptions {
            PropertyNamingPolicy = JsonNamingPolicy.KebabCaseLower,
            WriteIndented = WriteIndented,
        };

        options.Converters.Add(new PeopJsonConverter());
        options.Converters.Add(new ResourceJsonConverter());

        options.TypeInfoResolver = new DefaultJsonTypeInfoResolver()
            .WithAddedModifier(AddPolymorphismOptions(context));

        options.ReferenceHandler = new IdReferenceHandler();

        return options;
    }

    // This adds the capability for the JSON serializer to store and load concrete subclasses, even though interfaces are used as reference.
    // So each registered construction will get a discriminator based on their ID, so they don't overlap. Other than that, we register known sub-
    // types manually.
    private static Action<JsonTypeInfo> AddPolymorphismOptions(IGameContext context) {
        var derivedTypes = context.Constructions.FindAll().Select(c => new JsonDerivedType(c.ConstructionType, c.Id)).ToList();

        return (typeInfo) => {
            if (typeInfo.Kind == JsonTypeInfoKind.None || typeInfo.Type.IsSealed) return;

            typeInfo.PolymorphismOptions ??= new JsonPolymorphismOptions();
            if (typeInfo.Type.IsAssignableTo(typeof(IConstruction))) {
                typeInfo.PolymorphismOptions.DerivedTypes.AddRange(derivedTypes.Where(t => t.DerivedType.IsAssignableTo(typeInfo.Type)));
            }

            if (typeInfo.Type.IsAssignableTo(typeof(IStorage<IPeop>))) {
                typeInfo.PolymorphismOptions.DerivedTypes.Add(new JsonDerivedType(typeof(Storage<IPeop>), DefaultDiscriminator));
            }

            if (typeInfo.Type.IsAssignableTo(typeof(IStorage<IResource>))) {
                typeInfo.PolymorphismOptions.DerivedTypes.Add(new JsonDerivedType(typeof(Storage<IResource>), DefaultDiscriminator));
            }

            if (typeInfo.Type.IsAssignableTo(typeof(IPeop))) {
                typeInfo.PolymorphismOptions.DerivedTypes.Add(new JsonDerivedType(typeof(Peop), DefaultDiscriminator));
            }

            if (typeInfo.Type.IsAssignableTo(typeof(IResource))) {
                typeInfo.PolymorphismOptions.DerivedTypes.Add(new JsonDerivedType(typeof(Resource), DefaultDiscriminator));
            }

            if (typeInfo.PolymorphismOptions.DerivedTypes.Count == 0) {
                typeInfo.PolymorphismOptions = null;
            }
        };
    }

    public Savegame Load(IGameContext context, Stream input) {
        return JsonSerializer.Deserialize<Savegame>(input, CreateJsonOptions(context)) ?? new Savegame();
    }
}