namespace LP;

public interface IServiceProvider : IProvider<string, ServiceDescriptor>
{
    TType GetSingleton<TType>();
    object GetSingleton(string id);
}
public interface IServiceRegistry : IRegistry<string, ServiceDescriptor>;
public interface IServiceManager : IManager<string, ServiceDescriptor>, IServiceProvider, IServiceRegistry;