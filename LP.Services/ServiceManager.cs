namespace LP.Services;

public class ServiceManager : AbstractManager<Type, ServiceDescriptor>, IServiceManager {

    public TType Get<TType>() {
        return (TType) (object) Get(typeof(TType));
    }

    public TType GetSingleton<TType>()
    {
        throw new NotImplementedException();
    }
}