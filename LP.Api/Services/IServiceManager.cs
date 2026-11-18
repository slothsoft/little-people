namespace LP;

public interface IServiceProvider : IProvider<Type, ServiceDescriptor>
{
    TType GetSingleton<TType>();
}
public interface IServiceRegistry : IRegistry<Type, ServiceDescriptor>;
public interface IServiceManager : IManager<Type, ServiceDescriptor>, IServiceProvider, IServiceRegistry;