using Godot;
using LP.GameModes;
using LP.GodotGame.Audio;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.GameVisuals;

namespace LP.GodotGame.ConstructionVisuals;

public class BuildMouseMode(
	IGame game,
	ConstructionVisualView constructionPreview,
	ConstructionDescriptor descriptor,
	ConstructionVisual visual) : IMouseMode
{
	private static readonly Color ColorValid = new(0f, 1f, 0f);
	private static readonly Color ColorBlocked = new(1f, 0f, 0f);
	
	private ConstructionPlacement? _lastConstructionPlacement;
	
	public void Activate()
	{
		constructionPreview.Initialize(game.GameContext, visual);
		UpdateConstructionPreview();
		constructionPreview.Visible = true;
	}

	private void UpdateConstructionPreview()
	{
		var mousePosition = constructionPreview.GetGlobalMousePosition();
		var constructionPosition = new WorldPosition(
			mousePosition.X / BoardView.TileDisplaySize.X,
			mousePosition.Y / BoardView.TileDisplaySize.Y
		);
		_lastConstructionPlacement = game.CanPlaceAt(constructionPosition, descriptor);
		var position = _lastConstructionPlacement.Position.ToWorldPosition();
		constructionPreview.Position = new Vector2(
			position.X * BoardView.TileDisplaySize.X,
			position.Y * BoardView.TileDisplaySize.Y
		);
		constructionPreview.Modulate = _lastConstructionPlacement.Valid ? ColorValid : ColorBlocked;
	}

	public void Deactivate()
	{
		constructionPreview.Visible = false;
	}

	public void HandleInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion)
		{
			UpdateConstructionPreview();
		}
		if (@event is InputEventMouseButton mouseButton)
		{
			if (mouseButton is { ButtonIndex: MouseButton.Left, Pressed: true })
			{
				if (_lastConstructionPlacement is null || !_lastConstructionPlacement.Valid)
				{
					game.GameContext.GetService<AudioController>().PlaySfx(AudioController.SfxError);
					GD.Print($"Could not place because {_lastConstructionPlacement?.InvalidBecause}");
				}
				else
				{
					game.GameContext.GetService<AudioController>().PlaySfx(AudioController.SfxClick);
					game.PlaceAt(_lastConstructionPlacement.Position, descriptor);
				}
			}
		}
	}
}
