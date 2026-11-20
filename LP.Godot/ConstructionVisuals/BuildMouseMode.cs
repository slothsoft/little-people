using Godot;
using LP.GodotGame.GameVisuals;

namespace LP.GodotGame.ConstructionVisuals;

public class BuildMouseMode(
	IGameContext gameContext,
	ConstructionView constructionPreview,
	ConstructionDescriptor descriptor,
	ConstructionVisual visual) : IMouseMode
{
	
	public void Activate()
	{
		constructionPreview.Initialize(gameContext, descriptor, visual);
		constructionPreview.Position = constructionPreview.GetGlobalMousePosition();
		constructionPreview.Visible = true;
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
