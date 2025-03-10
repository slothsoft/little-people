namespace LP;

public interface IServiceProvider {
    TType Get<TType>();
    IEnumerable<ServiceDescriptor> FindAll();
}