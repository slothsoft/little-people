namespace LP;

public interface IGameExtension {

    string Id { get; }
    ICollection<string> DependsOnExtensions { get; }

    void RegisterConstructions(IConstructionCollection constructionCollection);
    void RegisterServices(IServiceCollection serviceCollection);
}