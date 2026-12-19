namespace LP.Peops;

public class PeopComponent : AbstractGameComponent {

    public override string Id => $"slothsoft.{nameof(PeopComponent)}";
    public override ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public override void RegisterPeops(IPeopRegistry peopsRegistry)
    {
        peopsRegistry.Register(new PeopDescriptor(
            PeopIds.IdBirb, 
            timeLeftToSimulate => new Peop(Guid.NewGuid().ToString())
            {
                TimeLeftToSimulate = timeLeftToSimulate,
            }));
    }
}