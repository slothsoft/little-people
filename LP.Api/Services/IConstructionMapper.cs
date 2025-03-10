namespace LP;

public interface IConstructionMapper {
    IDictionary<string, dynamic> ToMap(object construction);
    object FromMap(IDictionary<string, dynamic> construction);
}

public interface IConstructionMapper<TConstruction> : IConstructionMapper
    where TConstruction : class, IConstruction {

    IDictionary<string, dynamic> IConstructionMapper.ToMap(object construction) {
        return ToMap((TConstruction) construction);
    }
    IDictionary<string, dynamic> ToMap(TConstruction construction);

    object IConstructionMapper.FromMap(IDictionary<string, dynamic> construction) {
        return FromMap(construction);
    }
    TConstruction FromMap(IDictionary<string, dynamic> construction);
}