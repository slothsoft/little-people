using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Controllers;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.Utils;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;
using MouseModeController = LP.GodotGame.Common.Controllers.MouseModeController;

namespace LP.GodotGame.GameVisuals;

public class SelectGameObjectsMouseMode(IGame game, Func<Vector2> getGlobalMousePosition) : IMouseMode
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
            }
        }
    }
    
    private void Select()
    {
        var mousePosition = getGlobalMousePosition();
        var boardPosition = new WorldPosition(
            mousePosition.X / BoardView.TileDisplaySize.X,
            mousePosition.Y / BoardView.TileDisplaySize.Y
        );
        var construction = game.BaseBoard.GetConstructionPlacement(boardPosition);

        if (construction == null)
        {
            game.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxError);
            game.GameContext.GetService<ActionController>().ShowMessage("Hallo Welt!");
        } else {
            game.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxClick);
            game.GameContext.GetService<MouseModeController>().SwitchMode(new ConstructionSelectedMouseMode(game, construction));
        }
    }
}