namespace LP;

public interface IToDictionaryMapper {
    IDictionary<string, dynamic> ToMap(object construction);
    object FromMap(IDictionary<string, dynamic> construction);
}

public interface IToDictionaryMapper<TConstruction> : IToDictionaryMapper {

    IDictionary<string, dynamic> IToDictionaryMapper.ToMap(object construction) {
        return ToMap((TConstruction) construction);
    }
    IDictionary<string, dynamic> ToMap(TConstruction construction);

    object IToDictionaryMapper.FromMap(IDictionary<string, dynamic> construction) {
        return FromMap(construction)!;
    }
    new TConstruction FromMap(IDictionary<string, dynamic> construction);
}