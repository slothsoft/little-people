using LP.Constructions.Registry;

namespace LP.TestHarness;

public class TestConstructionsExtension : IGameExtension {

    public string Id { get; } = $"slothsoft.{nameof(TestConstructionsExtension)}";

    public void RegisterConstructions(IConstructionCollection constructionCollection) {
        constructionCollection.RegisterDefault<TestConstruction>();
    }
}