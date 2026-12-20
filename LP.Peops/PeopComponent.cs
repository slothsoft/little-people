namespace LP.Peops;

public class PeopComponent : AbstractGameComponent {

    public override string Id => $"slothsoft.{nameof(PeopComponent)}";
    public override ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public override void RegisterPeops(IPeopRegistry peopsRegistry)
    {
        peopsRegistry.Register(CreateBirbDescriptor());
    }

    private PeopDescriptor CreateBirbDescriptor()
    {
        var result = new PeopDescriptor(
            PeopIds.IdBirb,
            timeLeftToSimulate => new Peop(Guid.NewGuid().ToString())
            {
                TimeLeftToSimulate = timeLeftToSimulate,
            });
        result.Hunger.IncrementPerSecond = 1;
        result.Hunger.RecoveryPerSecond = 2;
        return result;
    }
}