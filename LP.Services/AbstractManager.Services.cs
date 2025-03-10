namespace LP.Services;

public class ServiceManager : AbstractManager<ServiceDescriptor, Type>, IServiceProvider, IServiceCollection {

    public TType Get<TType>() {
        return (TType) (object) Get(typeof(TType));
    }
}