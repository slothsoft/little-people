using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Utils;

[Tool]
public partial class SelectionView : Node2D
{
	public Vector2 Size
	{
		get;
		set
		{
			field = value;
			if (_fill is not null)
			{
				UpdateNodes();
			}
		}
	} = BoardView.TileDisplaySize.ToVector2();

	private Polygon2D _fill = null!;
	private Line2D _shadow = null!;
	private Line2D _outline = null!;
	
	public override void _Ready()
	{
		_fill = GetNode<Polygon2D>("%Fill");
		_shadow = GetNode<Line2D>("%Shadow");
		_outline = GetNode<Line2D>("%Outline");

		UpdateNodes();
	}
	
	private void UpdateNodes()
	{
		var polygon = new[]
		{
			new(0, 0),
			new(Size.X, 0),
			Size,
			new(0, Size.Y)
		};
		_fill.Polygon = polygon;
		_shadow.Points = polygon;
		_outline.Points = polygon;
	}
}
