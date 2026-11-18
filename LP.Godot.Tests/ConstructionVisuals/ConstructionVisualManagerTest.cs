using LP.GodotGame.ConstructionVisuals;
using LP.Services.Tests;

namespace LP.Godot.Tests.ConstructionVisuals;

[TestFixture]
public class ConstructionVisualManagerTest() : AbstractManagerTest<string, ConstructionVisual>(() => new ConstructionVisualManager())
{
    protected override ConstructionVisual CreateDescriptor1()
    {
        return new ConstructionVisual("id1");
    }

    protected override ConstructionVisual CreateDescriptor2()
    {
        return new ConstructionVisual("id2");
    }
}