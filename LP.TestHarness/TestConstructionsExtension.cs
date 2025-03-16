using LP.Constructions.Registry;

namespace LP.TestHarness;

public class TestConstructionsExtension : IGameExtension {

    public string Id { get; } = $"slothsoft.{nameof(TestConstructionsExtension)}";
    public ICollection<string> DependsOnExtensions { get; } = ArraySegment<string>.Empty;

    public void RegisterConstructions(IConstructionCollection constructionCollection) {
        constructionCollection.RegisterDefault<TestConstruction>();
    }

    public void RegisterServices(IServiceCollection serviceCollection) {
        // nothing to do
    }
}