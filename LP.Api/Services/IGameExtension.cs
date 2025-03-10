namespace LP;

public interface IGameExtension {

    public string Id { get; }

    public ICollection<string> DependsOnExtensions => [];

    public void RegisterConstructions(IConstructionCollection constructionCollection) {
        // can be implemented
    }

    public void RegisterServices(IServiceCollection serviceCollection) {
        // can be implemented
    }
}