using LP.GodotGame.ConstructionVisuals;
using LP.TestHarness;

namespace LP.Godot.Tests.ConstructionVisuals;

[TestFixture]
public class ConstructionVisualManagerTest() : AbstractManagerTest<string, ConstructionVisual>(() => new ConstructionVisualManager())
{
    protected override ConstructionVisual CreateDescriptor1()
    {
        return new ConstructionVisual("id1", null!, null!, string.Empty);
    }

    protected override ConstructionVisual CreateDescriptor2()
    {
        return new ConstructionVisual("id2", null!, null!, string.Empty);
    }
}