using Godot;

namespace LP.GodotGame.BoardDisplay;

[GlobalClass]
public partial class BiomeTileSet : Godot.Resource
{
    [Export]
    public string BiomeId { get; set; }
    
    [Export]
    public Texture2D Texture { get;  set; }
}