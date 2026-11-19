using Godot;
using LP.GodotGame.BoardVisuals;
using LP.Utils;

namespace LP.GodotGame.ConstructionVisuals;

public partial class ConstructionMenuItemView : Button
{
	private ILogger _logger;
	private TextureRect _texture;
	private Label _name;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_texture = GetNode<TextureRect>("Container/Texture");
		
		_name = GetNode<Label>("Container/Name");
	}

	public void Initialize(IGameContext gameContext, ConstructionDescriptor descriptor, ConstructionVisual visual)
	{
		_logger = gameContext.Logger.OfType<ConstructionMenuItemView>();
		if (_texture is null || _name is null)
		{
			_logger.Error("One of the components on this view is null!");
			return;
		}
		var atlas = new AtlasTexture
		{
			Atlas = visual.Texture,
			Region = new Rect2(0, 0, 256, 256)
		};
		_texture.Texture = atlas;
		_name.Text = descriptor.ConstructionType.Name;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
