using System.ComponentModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LP.Savegame.Json;

public class ConstructionsReadConverter : JsonConverter {

    private readonly ICollection<ConstructionDescriptor> _constructionDescriptors;

    public ConstructionsReadConverter(ICollection<ConstructionDescriptor> constructionDescriptors) {
        _constructionDescriptors = constructionDescriptors;
    }

    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) {
        throw new NotSupportedException("Cannot write with this instance of converter (=> AddTypeContractResolver)!");
    }

    public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer) {
        var jObject = JObject.Load(reader);

        // check that this is not a reference
        if (jObject.ContainsKey(IdReferenceResolver.PropertyReference)) {
            return serializer.ReferenceResolver!.ResolveReference(serializer, jObject.Value<string>(IdReferenceResolver.PropertyReference)!);
        }

        var type = jObject.Value<string>(AddTypeContractResolver.PropertyType);
        var constructionDescriptor = _constructionDescriptors.SingleOrDefault(d => d.Id == type)
                                     ?? throw new InvalidEnumArgumentException($"Could not find construction type with ID {type}!\n{jObject}");

        return jObject.ToObject(constructionDescriptor.ConstructionType, serializer);
    }

    public override bool CanConvert(Type objectType) {
        return objectType == typeof(IConstruction);
    }

    public override bool CanWrite => false;
}