using Newtonsoft.Json;

namespace LP.Savegame;

internal class ResourceJsonConverter : JsonConverter<IResource> {

    public override IResource? ReadJson(JsonReader reader, Type objectType, IResource? existingValue, bool hasExistingValue, JsonSerializer serializer) {
        return reader.Value?.ToString().ResourceFromJson();
    }

    public override void WriteJson(JsonWriter writer, IResource? resource, JsonSerializer serializer) {
        writer.WriteValue(resource?.ToJson());
    }
}