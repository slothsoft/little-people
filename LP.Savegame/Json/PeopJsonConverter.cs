using Newtonsoft.Json;
using static LP.Savegame.JsonUtils;

namespace LP.Savegame.Json;

internal class PeopJsonConverter : JsonConverter<IPeop> {

    public override IPeop? ReadJson(JsonReader reader, Type objectType, IPeop? existingValue, bool hasExistingValue, JsonSerializer serializer) {
        var value = reader.Value?.ToString();
        if (string.IsNullOrEmpty(value)) return null;
        var split = value.Split([CountSeparator], 7);
        var inventoryLength = split[6].Length - 2;
        var inventory = inventoryLength > 0 ? split[6].Substring(1, inventoryLength) : string.Empty;
        return new Peop(split[0], split[1]) {
            Count = int.Parse(split[2]),
            CurrentProgress = split[3].Length == 0 ? null : long.Parse(split[3]),
            TimeLeftToSimulate = split[4].Length == 0 ? null : long.Parse(split[4]),
            AllowPeopsMerge = bool.Parse(split[5]),
            Inventory = new Storage<IResource>(inventory.Split(StorageSeparator).Where(s => s.Length > 0).Select(r => r.ResourceFromJson()).OfType<IResource>()),
        };
    }

    public override void WriteJson(JsonWriter writer, IPeop? peop, JsonSerializer serializer) {
        writer.WriteValue(
            $"{peop!.Id}{CountSeparator}{peop.TypeId}{CountSeparator}{peop.Count}{CountSeparator}{peop.CurrentProgress}{CountSeparator}{peop.TimeLeftToSimulate}{CountSeparator}{peop.AllowPeopsMerge}{CountSeparator}" +
            $"({string.Join(StorageSeparator.ToString(), peop.Inventory.Select(i => i.ToJson()))})");
    }
}