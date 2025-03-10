namespace LP;

public interface IConstructionRegistry
{
    var type = typeof(IMyInterface);
    var types = AppDomain.CurrentDomain.GetAssemblies()
        .SelectMany(s => s.GetTypes())
        .Where(p => type.IsAssignableFrom(p));
    
    var services = new ServiceCollection();
    services.AddTransient<IMyInterface, MyClass>();
    var serviceProvider = services.BuildServiceProvider(); //ioc container
    serviceProvider.GetService<IMyInterface>();
}