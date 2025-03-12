using System.Text.Json;
using System.Text.Json.Serialization;
using static LP.Savegame.JsonUtils;

namespace LP.Savegame;

internal class ReferenceJsonConverter : JsonConverter<IPeop> {

    public override IPeop Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
        var split = reader.GetString()!.Split(CountSeparator, 5);
        var inventoryLength = split[4].Length - 1;
        var inventory = inventoryLength > 0 ? split[4][1..inventoryLength] : string.Empty;
        return new Peop(split[0]) {
            Count = int.Parse(split[1]),
            CurrentProgress = split[2].Length == 0 ? null : long.Parse(split[2]),
            TimeLeftToSimulate = split[3].Length == 0 ? null : long.Parse(split[3]),
            Inventory = new Storage<IResource>(inventory.Split(StorageSeparator).Where(s => s.Length > 0).Select(r => r.ResourceFromJson())),
        };
    }

    public override void Write(Utf8JsonWriter writer, IPeop peop, JsonSerializerOptions options) {
        writer.WriteStringValue(
            $"{peop.Id}{CountSeparator}{peop.Count}{CountSeparator}{peop.CurrentProgress}{CountSeparator}{peop.TimeLeftToSimulate}{CountSeparator}" +
            $"({string.Join(StorageSeparator, peop.Inventory.Select(i => i.ToJson()))})");
    }
}