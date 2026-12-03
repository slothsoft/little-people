using Godot;

namespace LP.GodotGame.BoardVisuals;

[GlobalClass]
public partial class BiomeTileSet : Godot.Resource
{
	[Export] public string BiomeId { get; set; } = null!;
	[Export] public Texture2D Texture { get;  set; } = null!;
	[Export] public Color ModulateColorForBackground { get;  set; } = Colors.Black;
}
