using System.ComponentModel;
using LP.Constructions.Registry;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace LP.Savegame.Json;

public class AddTypeContractResolver : DefaultContractResolver {

    internal const string PropertyType = "type";

    private static readonly string[] IgnoredConstructionProperties = ["id"];
    private static readonly string[] PeopSlideIgnoredProperties = ["origins", "targets"];

    private readonly ICollection<ConstructionDescriptor> _constructionDescriptors;

    public AddTypeContractResolver(ICollection<ConstructionDescriptor> constructionDescriptors) {
        _constructionDescriptors = constructionDescriptors;
    }

    protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization) {
        var result = base.CreateProperties(type, memberSerialization);
        if (typeof(IConstruction).IsAssignableFrom(type) && !type.IsAbstract) {
            var constructionDescriptor = _constructionDescriptors.SingleOrDefault(d => d.ConstructionType == type)
                                         ?? throw new InvalidEnumArgumentException($"Could not find construction type with type {type.Name}!");

            result.Add(CreateConstructionTypeProperty(constructionDescriptor));

            // constructions get an $id field
            foreach (var jsonProperty in result.Where(p => IgnoredConstructionProperties.Contains(p.PropertyName)).ToArray()) {
                result.Remove(jsonProperty);
            }

            // in the PeopSlide, origins and targets should not be serialized (since they are both just a single field)
            // TODO: maybe separate these above use cases into different contract resolvers?
            if (typeof(IConstruction).IsAssignableFrom(type) && !type.IsAbstract) {
                foreach (var jsonProperty in result.Where(p => PeopSlideIgnoredProperties.Contains(p.PropertyName)).ToArray()) {
                    result.Remove(jsonProperty);
                }
            }
        }

        return result;
    }

    private static JsonProperty CreateConstructionTypeProperty(ConstructionDescriptor descriptor) {
        return new JsonProperty {
            PropertyName = PropertyType,
            PropertyType = typeof(string),
            DeclaringType = typeof(IConstruction),
            ValueProvider = new ConstructionTypeValueProvider(descriptor),
            AttributeProvider = null,
            Readable = true,
            Writable = false,
            ShouldSerialize = _ => true,
        };
    }

    private class ConstructionTypeValueProvider(ConstructionDescriptor descriptor) : IValueProvider {
        public object GetValue(object target) {
            return descriptor.Id;
        }
        public void SetValue(object target, object? value) {
        }
    }

    protected override string ResolvePropertyName(string propertyName) {
        return propertyName.PascalCaseToKebabCase();
    }
}