using Godot;
using LP.GameModes;

namespace LP.GodotGame.BoardVisuals;

public partial class DebugGridView : Node2D
{
	[Export] public Font? DebugFont { get; set; }
	
	private IBoard _board = null!;

	public void Initialize(IBoard board)
	{
		_board = board;
		QueueRedraw();
	}

	public override void _Draw()
	{
		DrawGrid();
	}

	private void DrawGrid()
	{
		var font = DebugFont ?? ThemeDB.FallbackFont;
		const int fontSize = 8;
		var tileSizeX = BoardView.TileDisplaySize.X;
		var tileSizeY = BoardView.TileDisplaySize.Y;
		const int innerBorder = 1;

		var minX = _board.CalculateMinX();
		var minY = _board.CalculateMinY();
		var maxX = _board.CalculateMaxX();
		var maxY = _board.CalculateMaxY();
		
		for (var x = minX; x <= maxX; x++)
		{
			for (var y = minY; y <= maxY; y++)
			{
				var rect = new Rect2(
					x * tileSizeX,
					y * tileSizeY,
					tileSizeX,
					tileSizeY
				);
				DrawRect(rect, Colors.DarkOrange, false, 1);

				// coords on top left
				var topLeft = new Vector2(
					rect.Position.X + innerBorder,
					rect.Position.Y + fontSize + innerBorder
				);
				DrawString(
					font,
					topLeft,
					$"{x}|{y}",
					HorizontalAlignment.Left,
					tileSizeX - 2 * innerBorder,
					fontSize,
					Colors.White
				);

				// biome on bottom right
				var bottomRight = new Vector2(
					rect.Position.X + innerBorder,
					rect.Position.Y + rect.Size.Y - innerBorder
				);
				var biome = _board.GetBiome(new TilePosition(x, y));
				DrawString(
					font,
					bottomRight,
					biome.Id,
					HorizontalAlignment.Right,
					tileSizeX - 2 * innerBorder,
					fontSize,
					Colors.Yellow
				);
			}
		}
	}
}
