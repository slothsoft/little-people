using Newtonsoft.Json;

namespace LP.Savegame;

internal class ResourceJsonConverter : JsonConverter<IResource> {

    private const string Separator = ":";

    public override IResource? ReadJson(JsonReader reader, Type objectType, IResource? existingValue, bool hasExistingValue, JsonSerializer serializer) {
        var split = reader.Value!.ToString()!.Split(Separator);
        return new Resource(split[0], int.Parse(split[1]));
    }

    public override void WriteJson(JsonWriter writer, IResource? value, JsonSerializer serializer) {
        writer.WriteValue(value!.ToJson());
    }
}