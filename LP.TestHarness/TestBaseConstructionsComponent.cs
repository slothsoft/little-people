namespace LP.TestHarness;

public class TestBaseConstructionsComponent : IGameComponent {

    public string Id { get; } = $"slothsoft.{nameof(TestBaseConstructionsComponent)}";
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