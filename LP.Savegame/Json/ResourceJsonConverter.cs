using System.Text.Json;
using System.Text.Json.Serialization;

namespace LP.Savegame;

internal class ResourceJsonConverter : JsonConverter<IResource> {

    private const string Separator = ":";

    public override IResource Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
        var split = reader.GetString()!.Split(Separator);
        return new Resource(split[0], int.Parse(split[1]));
    }

    public override void Write(Utf8JsonWriter writer, IResource resource, JsonSerializerOptions options) {
        writer.WriteStringValue(resource.ToJson());
    }
}