namespace LP.TestHarness;

public class TestPeopComponent : IGameComponent {

    public string Id => $"slothsoft.{nameof(TestPeopComponent)}";
    public ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public void RegisterConstructions(IConstructionRegistry constructionRegistry) {
        constructionRegistry.Register(ConstructionDescriptor.OfType<TestConstruction>(new Dictionary<string, int>()));
    }

    public void RegisterPeops(IPeopRegistry peopsRegistry)
    {
        // nothing to do
    }

    public void RegisterServices(IServiceManager serviceManager) {
        // nothing to do
    }
}