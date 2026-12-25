namespace LP.Peops;

public class PeopComponent : AbstractGameComponent {

    public override string Id => $"slothsoft.{nameof(PeopComponent)}";
    public override ICollection<string> DependsOnExtensions { get; } = Array.Empty<string>();

    public override void RegisterPeops(IPeopRegistry peopsRegistry)
    {
        peopsRegistry.Register(CreateBirbDescriptor());
        peopsRegistry.Register(CreateUnknownDescriptor());
    }

    private static PeopDescriptor CreateBirbDescriptor()
    {
        var result = new PeopDescriptor(
            PeopIds.IdBirb,
            timeLeftToSimulate => new Peop(Guid.NewGuid().ToString())
            {
                TimeLeftToSimulate = timeLeftToSimulate,
            });
        return result;
    }
    
    private static PeopDescriptor CreateUnknownDescriptor()
    {
        const string id = "unknown";
        var result = new PeopDescriptor(
            id,
            timeLeftToSimulate => new Peop(Guid.NewGuid().ToString(), TypeId: id)
            {
                TimeLeftToSimulate = timeLeftToSimulate,
            });
        result.Hunger.IncrementPerSecond *= 2;
        result.Hunger.PassiveIncrementPerSecond *= 2;
        result.Fatigue.IncrementPerSecond /= 2;
        result.Fatigue.PassiveIncrementPerSecond /= 2;
        return result;
    }
}