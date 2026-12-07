using GdUnit4;
using Godot;
using LP.GodotGame.ResourceVisuals;
using static GdUnit4.Assertions;

namespace LP.Godot.IntegrationTests;

[TestSuite]
[RequireGodotRuntime]
public class ResourceViewSceneTest
{
    [TestCase]
    public void ResourceViewScene_LoadsItsGodotScriptAndChildNodes()
    {
        var runner = ISceneRunner.Load<ResourceView>(
            "res://ResourceVisuals/ResourceView.tscn",
            true
        );

        var view = runner.Scene();

        AssertObject(view).IsInstanceOf<ResourceView>();
        AssertObject(view.GetNodeOrNull<Sprite2D>("Sprite2D")).IsNotNull();
        AssertThat(view.InputPickable).IsTrue();
    }
}
