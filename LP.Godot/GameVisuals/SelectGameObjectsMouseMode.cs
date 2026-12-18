using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Controllers;
using LP.GodotGame.ConstructionVisuals;
using LP.GodotGame.Utils;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;
using MouseModeController = LP.GodotGame.Common.Controllers.MouseModeController;

namespace LP.GodotGame.GameVisuals;

public class SelectGameObjectsMouseMode(IGame game, SelectionView selectionView, ConstructionStatusView constructionStatusView) : IMouseMode
{

    public void Activate()
    {
    }


    public void Deactivate()
    {
    }

    public void HandleInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion)
        {
        }

        if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton is { ButtonIndex: MouseButton.Left, Pressed: true })
            {
                Select();
            } else if (mouseButton is { ButtonIndex: MouseButton.Right, Pressed: true })
            {
                Deselect();
            }
        }
    }

    private void Select()
    {
        var mousePosition = selectionView.GetGlobalMousePosition();
        var boardPosition = new WorldPosition(
            mousePosition.X / BoardView.TileDisplaySize.X,
            mousePosition.Y / BoardView.TileDisplaySize.Y
        );
        var construction = game.BaseBoard.GetConstructionPlacement(boardPosition);

        if (construction == null)
        {
            Deselect();
        } else
        {
            game.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxClick);
            
            selectionView.Visible = true;
            selectionView.Position = construction.Position.ToWorldPosition().ToVector2() * BoardView.TileDisplaySize.ToVector2();
            
            constructionStatusView.Visible = true;
            constructionStatusView.Construction = construction.Construction;
            var statusSize = constructionStatusView.Size;
            constructionStatusView.Position = selectionView.Position + new Vector2(selectionView.Size.X * 1.1f, - statusSize.Y / 2);
        }
    }
    
    private void Deselect()
    {
        if (selectionView.Visible)
        {
            game.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxBack);
            selectionView.Visible = false;
            constructionStatusView.Visible = false;
        }
    }

}