using LP.GodotGame.PeopVisuals;
using LP.TestHarness;

namespace LP.Godot.Tests.PeopVisuals;

[TestFixture]
public class PeopVisualManagerTest() : AbstractManagerTest<string, PeopVisual>(() => new PeopVisualManager())
{
    protected override PeopVisual CreateDescriptor1()
    {
        return new PeopVisual("id1", null!, null!, null!);
    }

    protected override PeopVisual CreateDescriptor2()
    {
        return new PeopVisual("id2", null!,null!,  null!);
    }
}