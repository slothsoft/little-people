namespace LP;

public record ServiceDescriptor(Type Id) : IHasId<Type> {
    public Type Id { get; init; } = Id;
}