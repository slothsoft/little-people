namespace LP;

public record ServiceDescriptor(Type Id) : IHasId<Type> {
    public Type Id { get; set; } = Id;
    
    public bool IsSameAs(IHasId<Type> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}