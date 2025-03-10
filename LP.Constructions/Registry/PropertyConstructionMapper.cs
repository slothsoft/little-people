namespace LP.Constructions.Registry;

public class PropertyConstructionMapper<TConstruction> : IConstructionMapper<TConstruction>
    where TConstruction : class, IConstruction {

    public IDictionary<string, dynamic> ToMap(TConstruction construction) {
        throw new NotImplementedException();
    }
    public TConstruction FromMap(IDictionary<string, dynamic> construction) {
        throw new NotImplementedException();
    }
}