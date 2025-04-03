using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LP.Savegame;

internal class StorageJsonConverter<TItem> : JsonConverter<IStorage<TItem>>
    where TItem : class, IHasId, IHasCount {

    public override IStorage<TItem>? ReadJson(JsonReader reader, Type objectType, IStorage<TItem>? existingValue, bool hasExistingValue,
        JsonSerializer serializer) {
        var jArray = JArray.Load(reader);
        var array = jArray.ToObject<TItem[]>(serializer);
        var result = existingValue ?? new Storage<TItem>();
        if (array != null) {
            result.AddRange(array);
        }

        return result;
    }

    public override void WriteJson(JsonWriter writer, IStorage<TItem>? value, JsonSerializer serializer) {
        writer.WriteStartArray();
        if (value != null) {
            foreach (var item in value) {
                serializer.Serialize(writer, item, typeof(TItem));
            }
        }

        writer.WriteEndArray();
    }
}