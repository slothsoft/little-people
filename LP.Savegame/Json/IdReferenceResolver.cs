using Newtonsoft.Json.Serialization;

namespace LP.Savegame.Json;

public class IdReferenceResolver : IReferenceResolver {

    internal const string PropertyReference = "$ref";

    private readonly Dictionary<string, object> _references = new();

    public void AddReference(object context, string reference, object value) {
        _references[reference] = value;
        if (value is IConstruction construction) {
            construction.Id = reference;
        }
    }

    public string GetReference(object context, object value) {
        if (value is IConstruction construction) {
            _references[construction.Id] = value;
            return construction.Id;
        }

        if (value is IHasId hasId) {
            return hasId.Id;
        }

        return null!;
    }

    public bool IsReferenced(object context, object value) {
        if (value is IConstruction construction) {
            return _references.ContainsKey(construction.Id);
        }

        return false;
    }

    public object ResolveReference(object context, string referenceId) {
        return _references.TryGetValue(referenceId, out var result) ? result : null!;
    }
}