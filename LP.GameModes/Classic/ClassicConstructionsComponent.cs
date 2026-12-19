using LP.Constructions;
using LP.Services;

namespace LP.GameModes.Classic;

public class ClassicConstructionsComponent : AbstractGameComponent {

    public override string Id { get; } = $"slothsoft.{nameof(ClassicConstructionsComponent)}";
    public override ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public override void RegisterConstructions(IConstructionRegistry constructionRegistry) {
        constructionRegistry.Register(ConstructionDescriptor.OfType<GeneralSlide>(new Dictionary<string, int>
        {
            { ResourceIds.IdLog, 1 },
        }));
    }
}