using System.Text.Json.Serialization;

namespace LP.Savegame.Tests.Json;

public class IdReferenceHandler : ReferenceHandler {

    public override ReferenceResolver CreateResolver() {
        return new IdReferenceResolver();
    }
}

public class IdReferenceResolver : ReferenceResolver {

    private readonly Dictionary<string, object> _references = new();

    public override void AddReference(string referenceId, object value) {
        _references[referenceId] = value;
        if (value is IConstruction construction) {
            construction.Id = referenceId;
        }
    }

    public override string GetReference(object value, out bool alreadyExists) {
        if (value is IConstruction construction) {
            alreadyExists = _references.ContainsKey(construction.Id);
            _references[construction.Id] = value;
            return construction.Id;
        }

        alreadyExists = false;
        if (value is IHasId hasId) {
            return hasId.Id;
        }

        return null!;
    }

    public override object ResolveReference(string referenceId) {
        return _references.GetValueOrDefault(referenceId)!;
    }
}