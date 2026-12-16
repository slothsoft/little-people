using Godot;
using LP.GodotGame.Common.Controllers;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.Utils;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;

namespace LP.GodotGame.GameVisuals;

public class ConstructionSelectedMouseMode(IGame game, ConstructionPlacement selectedConstruction) : IMouseMode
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
        game.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxSlurp);
        game.GameContext.GetService<ActionController>().ShowMessage($"Yay {selectedConstruction.Construction.Id}!");
    }
}