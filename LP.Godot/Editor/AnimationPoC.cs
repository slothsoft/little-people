using Godot;
using LP.GodotGame.PeopVisuals;

namespace LP.GodotGame.Editor;

[Tool]
public partial class AnimationPoC : Node2D
{
	private AnimatedSprite2D _frameByFrame = null!;
	private AnimationPlayer _dropAnimationPlayer = null!;

	public override void _Ready()
	{
		_frameByFrame = GetNode<AnimatedSprite2D>("FrameByFrame");

		_dropAnimationPlayer = GetNode<AnimationPlayer>("Drop/Sweat/AnimationPlayer");

		var peopVisualManager = GodotComponent.CreateEditorPeopVisualManager();
		var peopVisuals = peopVisualManager.FindAll().ToArray();
		var animationViews = GetChildren().OfType<PeopAnimationView>().ToArray();
		
		for (var i = 0; i < animationViews.Length; i++)
		{
			var animationView = animationViews[i];
			animationView.Initialize(peopVisuals[i % peopVisuals.Length]);
		}
		
		CreateFrameByFrameAnimation();
		CreateSweatDropAnimation();
	}

	private void CreateFrameByFrameAnimation()
	{
		var frames = new SpriteFrames();

		// create animation with ID
		frames.AddAnimation("working");

		// load sprite sheet
		var texture = GD.Load<Texture2D>("res://Assets/Trash/rocky-peop.png");

		// add frames
		for (var i = 0; i < 19; i++)
		{
			var atlas = new AtlasTexture
			{
				Atlas = texture,
				Region = new Rect2(i * 16, 0, 16, 16)
			};

			frames.AddFrame("working", atlas);
		}

		// config
		frames.SetAnimationSpeed("working", 8);
		frames.SetAnimationLoopMode("working", SpriteFrames.LoopMode.Linear);

		_frameByFrame.SpriteFrames = frames;

		// show and play
		_frameByFrame.Play("working");
	}

	private void CreateSweatDropAnimation()
	{
		var animation = new Animation
		{
			Length = 0.8,
			LoopMode = Animation.LoopModeEnum.Linear
		};

		// Position track
		var positionTrack = animation.AddTrack(Animation.TrackType.Value);
		animation.TrackSetPath(positionTrack, ".:position");
		animation.TrackSetInterpolationType(
			positionTrack,
			Animation.InterpolationType.Cubic);

		animation.TrackInsertKey(positionTrack, 0.0, new Vector2(60, 0));
		animation.TrackInsertKey(positionTrack, 0.8, new Vector2(60, 70));

		// Opacity track
		var opacityTrack = animation.AddTrack(Animation.TrackType.Value);
		animation.TrackSetPath(opacityTrack, ".:modulate:a");

		animation.TrackInsertKey(opacityTrack, 0.0, 0.0f);
		animation.TrackInsertKey(opacityTrack, 0.15, 1.0f);
		animation.TrackInsertKey(opacityTrack, 0.6, 1.0f);
		animation.TrackInsertKey(opacityTrack, 0.8, 0.0f);

		var library = _dropAnimationPlayer.GetAnimationLibrary("");
		library.AddAnimation("sweat", animation);
		_dropAnimationPlayer.Play("sweat");
	}
}
