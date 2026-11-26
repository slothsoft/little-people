using LP.GodotGame.ResourceVisuals;
using LP.TestHarness;

namespace LP.Godot.Tests.ResourceVisuals;

[TestFixture]
public class ResourceVisualManagerTest() : AbstractManagerTest<string, ResourceVisual>(() => new ResourceVisualManager())
{
    protected override ResourceVisual CreateDescriptor1()
    {
        return new ResourceVisual("id1", null!, null!);
    }

    protected override ResourceVisual CreateDescriptor2()
    {
        return new ResourceVisual("id2", null!, null!);
    }
}