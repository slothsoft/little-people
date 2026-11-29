using LP.Constructions;
using LP.TestHarness;

namespace LP.Services.Tests;

[TestFixture]
public class ConstructionManagerTest() : AbstractManagerTest<string, ConstructionDescriptor>(() => new ConstructionManager())
{
    protected override ConstructionDescriptor CreateDescriptor1()
    {
        return new ConstructionDescriptor(
            Id: nameof(Warehouse).PascalCaseToKebabCase(),
            Factory: () => new Warehouse(),
            new ResourceCost(new Dictionary<string, int>()),
            ConstructionType: typeof(Warehouse));
    }

    protected override ConstructionDescriptor CreateDescriptor2()
    {
        return new ConstructionDescriptor(
            Id: nameof(PeopleSource).PascalCaseToKebabCase(),
            Factory: () => new PeopleSource(),
            new ResourceCost(new Dictionary<string, int>()),
            ConstructionType: typeof(PeopleSource));
    }
}