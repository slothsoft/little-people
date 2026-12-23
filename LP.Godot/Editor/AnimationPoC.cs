using Godot;

[Tool]
public partial class AnimationPoC : Node2D
{
	private AnimatedSprite2D _frameByFrame = null!;
	private AnimationPlayer _stretchAnimationPlayer = null!;
	private Sprite2D _bob = null!;
	private AnimationPlayer _bobAnimationPlayer = null!;
	private AnimationPlayer _dropAnimationPlayer = null!;

	public override void _Ready()
	{
		_frameByFrame = GetNode<AnimatedSprite2D>("FrameByFrame");

		_stretchAnimationPlayer = GetNode<AnimationPlayer>("Stretch/AnimationPlayer");

		_bob = GetNode<Sprite2D>("Bob");
		_bobAnimationPlayer = GetNode<AnimationPlayer>("Bob/AnimationPlayer");

		_dropAnimationPlayer = GetNode<AnimationPlayer>("Drop/Sweat/AnimationPlayer");

		CreateFrameByFrameAnimation();
		CreateSquashAndStretchAnimation();
		CreateBobUpAndDownAnimation();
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
		frames.SetAnimationLoop("working", true);

		_frameByFrame.SpriteFrames = frames;

		// show and play
		_frameByFrame.Play("working");
	}

	private void CreateSquashAndStretchAnimation()
	{
		var animation = new Animation();
		animation.Length = 0.6;
		animation.LoopMode = Animation.LoopModeEnum.Linear;

		var track = animation.AddTrack(Animation.TrackType.Value);
		animation.TrackSetInterpolationType(track, Animation.InterpolationType.Cubic);

		animation.TrackSetPath(track, ".:scale");

		// start position
		animation.TrackInsertKey(track, 0.0, Vector2.One);

		// squash
		animation.TrackInsertKey(track, 0.15, new Vector2(1.08f, 0.92f));

		// stretch
		animation.TrackInsertKey(track, 0.3, new Vector2(0.94f, 1.06f));

		// back again
		animation.TrackInsertKey(track, 0.6, Vector2.One);


		var library = new AnimationLibrary();
		library.AddAnimation("working", animation);

		_stretchAnimationPlayer.AddAnimationLibrary("", library);
		_stretchAnimationPlayer.Play("working");
	}


	private void CreateBobUpAndDownAnimation()
	{
		var animation = new Animation
		{
			Length = 1.2,
			LoopMode = Animation.LoopModeEnum.Linear
		};

		// Scale track
		var scaleTrack = animation.AddTrack(Animation.TrackType.Value);
		animation.TrackSetPath(scaleTrack, ".:scale");
		animation.TrackSetInterpolationType(scaleTrack, Animation.InterpolationType.Cubic);

		animation.TrackInsertKey(scaleTrack, 0.0, new Vector2(1.0f, 1.0f));
		animation.TrackInsertKey(scaleTrack, 0.3, new Vector2(1.04f, 0.97f));
		animation.TrackInsertKey(scaleTrack, 0.6, new Vector2(0.98f, 1.03f));
		animation.TrackInsertKey(scaleTrack, 1.2, new Vector2(1.0f, 1.0f));

		// Position track
		var positionTrack = animation.AddTrack(Animation.TrackType.Value);
		animation.TrackSetPath(positionTrack, ".:position");
		animation.TrackSetInterpolationType(positionTrack, Animation.InterpolationType.Cubic);

		var startPosition = _bob.Position;

		animation.TrackInsertKey(positionTrack, 0.0, startPosition);
		animation.TrackInsertKey(positionTrack, 0.3, startPosition + new Vector2(1, 1));
		animation.TrackInsertKey(positionTrack, 0.6, startPosition + new Vector2(-1, -1));
		animation.TrackInsertKey(positionTrack, 1.2, startPosition);

		// Rotation track
		var rotationTrack = animation.AddTrack(Animation.TrackType.Value);
		animation.TrackSetPath(rotationTrack, ".:rotation");
		animation.TrackSetInterpolationType(rotationTrack, Animation.InterpolationType.Cubic);

		animation.TrackInsertKey(rotationTrack, 0.0, 0.0f);
		animation.TrackInsertKey(rotationTrack, 0.3, 0.1f);
		animation.TrackInsertKey(rotationTrack, 0.6, -0.1f);
		animation.TrackInsertKey(rotationTrack, 1.2, 0.0f);

		var library = new AnimationLibrary();
		library.AddAnimation("working", animation);

		_bobAnimationPlayer.AddAnimationLibrary("", library);
		_bobAnimationPlayer.Play("working");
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

		var library = new AnimationLibrary();
		library.AddAnimation("sweat", animation);
		
		_dropAnimationPlayer.RootNode = new NodePath("..");
		_dropAnimationPlayer.AddAnimationLibrary("", library);
		_dropAnimationPlayer.Play("sweat");
	}
}
