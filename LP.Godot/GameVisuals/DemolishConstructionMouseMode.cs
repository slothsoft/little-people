using Godot;
using LP.GodotGame.Common.Controllers;
using LP.GodotGame.Common.Hud;
using LP.GodotGame.ConstructionVisuals;
using LP.GodotGame.Utils;
using LP.Utils;
using AudioController = LP.GodotGame.Common.Controllers.AudioController;
using NodePicker = LP.GodotGame.Common.Controllers.NodePicker;

namespace LP.GodotGame.GameVisuals;

public class DemolishConstructionMouseMode(IGame game, NodePicker nodePicker) : IMouseMode
{
    private static readonly Color ColorSelectable = new(0.8f, 0.8f, 0f);

    private ConstructionView? _lastConstruction;
    private Color? _lastModulate;

    public void Activate()
    {
    }

    public void Deactivate()
    {
        DeselectLastConstruction();
    }

    public void HandleInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
        {
            HandleMouseMoveInput(mouseMotion);
        }

        if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton is { ButtonIndex: MouseButton.Left, Pressed: true })
            {
                HandleLeftClickInput(mouseButton);
            }
        }
    }

    private void HandleMouseMoveInput(InputEventMouseMotion mouseMotion)
    {
        var construction = nodePicker.PickObject<ConstructionView>(mouseMotion.Position);

        // no changes with the construction, so just return quietly
        if (construction == _lastConstruction)
        {
            return;
        }

        DeselectLastConstruction();
        SelectConstruction(construction);
    }

    private void DeselectLastConstruction()
    {
        if (_lastConstruction is not null)
        {
            _lastConstruction.Modulate = _lastModulate ?? Colors.White;
            _lastConstruction = null;
            _lastModulate = null;
        }
    }
    
    private void SelectConstruction(ConstructionView? construction)
    {
        _lastConstruction = construction;
        if (_lastConstruction is not null)
        {
            _lastModulate = _lastConstruction.Modulate;
            _lastConstruction.Modulate = ColorSelectable;
        }
    }

    private void HandleLeftClickInput(InputEventMouseButton mouseMotion)
    {
        if (_lastConstruction is null)
        {
            game.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxError);
            return;
        }

        game.GameContext.GetService<AudioController>().PlaySfx(AudioFiles.SfxClick);
        var construction = _lastConstruction.Construction;
        if (construction is null)
        {
            game.GameContext.Logger.OfType<DemolishConstructionMouseMode>().Error("Construction of construction view is null somehow!");
            return;
        }

        game.DemolishConstruction(construction);
        _lastModulate = null;
        _lastConstruction = null;
    }
}