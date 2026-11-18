namespace LP;

public interface IGameComponent {

    string Id { get; }
    ICollection<string> DependsOnExtensions { get; }

    void RegisterConstructions(IConstructionRegistry constructionRegistry);
    void RegisterServices(IServiceManager serviceManager);
}