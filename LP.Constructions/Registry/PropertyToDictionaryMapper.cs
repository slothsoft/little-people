namespace LP.Constructions.Registry;

public class PropertyToDictionaryMapper<TConstruction> : IToDictionaryMapper<TConstruction>
    where TConstruction : class, IConstruction {

    public IDictionary<string, dynamic> ToMap(TConstruction construction) {
        var result = new Dictionary<string, dynamic>();
        foreach (var pv in construction.GetType()
                     .GetProperties()
                     .Select(p => (Property: p.Name, Value: p.GetValue(construction)))
                     .Where(pv => pv.Value != null)) {
            result[pv.Property] = pv.Value!;
        }

        return result;
    }

    public TConstruction FromMap(IDictionary<string, dynamic> construction) {
        throw new NotImplementedException();
    }
}