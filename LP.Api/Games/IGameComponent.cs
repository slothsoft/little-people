namespace LP;

public interface IGameComponent {

    string Id { get; }
    ICollection<string> DependsOnExtensions { get; }

    void RegisterConstructions(IConstructionRegistry constructionRegistry);
    void RegisterPeops(IPeopRegistry peopsRegistry);
    void RegisterServices(IServiceManager serviceManager);
}