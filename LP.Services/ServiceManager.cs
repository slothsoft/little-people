namespace LP.Services;

public class ServiceManager : AbstractManager<string, ServiceDescriptor>, IServiceManager {

    private readonly IDictionary<string, object?> _singletons = new Dictionary<string, object?>();
    
    public TType GetSingleton<TType>()
    {
        return (TType)GetSingleton(typeof(TType).FullName!);
    }

    public object GetSingleton(string id)
    {
        if (_singletons.TryGetValue(id, out var singleton))
        {
            return singleton!;
        }
        singleton = Get(id).Creator();
        _singletons[id] = singleton;
        return singleton;
    }
}