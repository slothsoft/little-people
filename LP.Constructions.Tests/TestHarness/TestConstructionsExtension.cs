using LP.Constructions.Registry;
using LP.Constructions.Tests;

namespace LP.Constructions;

public class TestConstructionsExtension : IGameExtension {

    public string Id { get; } = $"slothsoft.{nameof(TestConstructionsExtension)}";

    public void RegisterConstructions(IConstructionCollection constructionCollection) {
        constructionCollection.RegisterDefault<TestConstruction>();
    }
}