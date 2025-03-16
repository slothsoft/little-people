using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LP.Savegame;

internal class StorageJsonConverter<TItem> : JsonConverter<IStorage<TItem>>
    where TItem : class, IHasId, IHasCount {

    public override IStorage<TItem>? ReadJson(JsonReader reader, Type objectType, IStorage<TItem>? existingValue, bool hasExistingValue,
        JsonSerializer serializer) {
        var jArray = JArray.Load(reader);
        var array = jArray.ToObject<TItem[]>(serializer);
        return array == null ? new Storage<TItem>() : new Storage<TItem>(array);
    }

    public override bool CanWrite => false;

    public override void WriteJson(JsonWriter writer, IStorage<TItem>? value, JsonSerializer serializer) {
        throw new NotSupportedException("Cannot write with this instance of converter (=> default collection coverter)!");
    }
}