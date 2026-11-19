using Godot;
using LP.GodotGame.GameVisuals;
using LP.Utils;

namespace LP.GodotGame.ConstructionVisuals;

public class BuildMouseMode(
	ConstructionView constructionPreview,
	ConstructionDescriptor descriptor,
	ConstructionVisual visual) : IMouseMode
{
	private ILogger _logger = new GodotLogger().OfType<BuildMouseMode>();
	
	public void Activate()
	{
		constructionPreview.Visible = true;
		constructionPreview.Position = constructionPreview.GetGlobalMousePosition();
	}

	public void Deactivate()
	{
		constructionPreview.Visible = false;
	}

	public void HandleInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton)
		{
		}
		if (@event is InputEventMouseMotion motion)
		{
			constructionPreview.Position = constructionPreview.GetGlobalMousePosition();
		}
	}
}
