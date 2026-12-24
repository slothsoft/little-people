using Godot;
using LP.GodotGame.Common.Animations;
using LP.GodotGame.Common.Animations.Impl;
using LP.Utils;

namespace LP.GodotGame.PeopVisuals;

[Tool]
public partial class PeopAnimationView : AnimationView<PeopAnimationView.Type>
{
	public enum Type
	{
		Default,
		/**/ Idle,
		/**/ Working,
		/******/ Chopping, 
		/**/ Resting,
		/******/ Sleeping,
		/******/ Eating, 
		/******/ Breathing,
	}

	[Export]
	public Type Animation { get; set; } = Type.Default;
	
	public override void _Ready()
	{
		base._Ready();
		
		Fallbacks.AddRange(new Dictionary<Type, Type>
		{
			{ Type.Idle, Type.Default },

			{ Type.Working, Type.Default },
			{ Type.Chopping, Type.Working },

			{ Type.Resting, Type.Default },
			{ Type.Sleeping, Type.Resting },
			{ Type.Breathing, Type.Resting },
			{ Type.Eating, Type.Resting },
		});
		
		if (Engine.IsEditorHint())
		{
		}
		Initialize(PeopVisual.Default);
	}

	public void Initialize(PeopVisual visual)
	{
		// add all the animations we can do
		var animations = CreateDefaultAnimations(visual);
		// animations.AddRange(visual.Animations);
		Initialize(animations);
		
		// set default animation
		PlayAnimation(Animation);
	}

	private static IDictionary<Type, IAnimation> CreateDefaultAnimations(PeopVisual visual)
	{
		return new Dictionary<Type, IAnimation>
		{
			{ Type.Default, new SingleTextureAnimation(visual.Texture, new Rect2(0, 0, 128, 128)) },
		};
	}
}
