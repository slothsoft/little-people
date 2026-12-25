using Godot;
using LP.GodotGame.BoardVisuals;
using LP.GodotGame.Common.Animations;
using LP.GodotGame.Common.Animations.Impl;
using LP.GodotGame.PeopVisuals.Animations;
using LP.GodotGame.Utils;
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
			Initialize(PeopVisual.Default);
		}
	}
	
	public void Initialize(PeopVisual visual, Color? bodyColor = null, int tileIndex = 0, Vector2? displaySize = null)
	{
		if (Material != null)
		{
			var material = (ShaderMaterial) Material.Duplicate();
			material.SetShaderParameter("birb_color", bodyColor ?? Colors.Crimson);
			Body.Material = material;
		}
		
		// add all the animations we can do
		var animations = CreateDefaultAnimations(visual);
		animations.AddOrReplaceRange(visual.Animations);
		
		var textures = CreateDefaultTextures(visual, tileIndex);
		textures.AddOrReplaceRange(visual.AnimationTextures);
		
		Initialize(animations, textures);

		// set default animation
		PlayAnimation(Animation);
		
		// set correct size
		displaySize ??= BoardView.PeopDisplaySize.ToVector2();
		Body.SetScaleToTargetSize(displaySize.Value);
	}

	private static IDictionary<Type, IAnimation> CreateDefaultAnimations(PeopVisual visual)
	{
		return new Dictionary<Type, IAnimation>
		{
			{ Type.Default, new NoAnimation() },
			{ Type.Idle, new IdleAnimation() },
			{ Type.Working, new WorkingAnimation() },
			{ Type.Eating, new EatingCrumbsAnimation
			{
				Color = Colors.Crimson,
				Position = BoardView.PeopDisplaySize.ToVector2() / 2,
			}
			},
			{ Type.Sleeping, new SleepingAnimation() },
		};
	}
	
	private static IDictionary<Type, IAnimationTexture> CreateDefaultTextures(PeopVisual visual, int  tileIndex)
	{
		var tileRegion = new Rect2(tileIndex * 128, 0, 128, 128);
		return new Dictionary<Type, IAnimationTexture>
		{
			{ Type.Default, new BlinkAnimationTexture(visual.Texture, visual.TextureBlink, tileRegion) },
			{ Type.Sleeping, new SingleTextureAnimationTexture(visual.TextureBlink, tileRegion) },
		};
	}
}
