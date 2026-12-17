using Godot;

namespace LP.GodotGame.Common;

[Tool]
[GlobalClass]
public partial class LightDefinition : Godot.Resource
{
    [Export]
    public float Energy { get; set; } = 1f;
    [Export]
    public Color LightColor { get; set; } = Colors.White;
    [Export]
    public Color ShadowColor { get; set; } = Colors.Black;
}