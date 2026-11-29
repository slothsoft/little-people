namespace LP;

public record ServiceDescriptor(string Id, Func<object> Creator) : IHasId<string> {

    public static ServiceDescriptor ForType(Type type)
    {
        return new ServiceDescriptor(type.FullName!, () => Activator.CreateInstance(type)!);
    }
    
    public static ServiceDescriptor ForSingleton<TSingleton>(TSingleton singleton)
    {
        return new ServiceDescriptor(singleton!.GetType().FullName!, () => singleton);
    }
    
    public string Id { get; set; } = Id;
    public Func<object> Creator { get; set; } = Creator;
    
    public bool IsSameAs(IHasId<string> other) {
        return GetType() == other.GetType() && Id == other.Id;
    }
}