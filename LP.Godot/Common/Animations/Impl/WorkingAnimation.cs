using Godot;
using LP.GodotGame.Utils;

namespace LP.GodotGame.Common.Animations.Impl;

/// <summary>
/// Rotates the sprite to the right to simulate a "working" animation.
/// </summary>
public class WorkingAnimation : IAnimation
{
    public void Start(IAnimationViewContext context)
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

        var bodyParent = context.Body.GetParent<Node2D>();
        var startPosition = bodyParent.Position;
        var size = context.Body.GetSize();
        var attack = size / 120;
        
        animation.TrackInsertKey(positionTrack, 0.0, startPosition);
        animation.TrackInsertKey(positionTrack, 0.3, startPosition + attack);
        animation.TrackInsertKey(positionTrack, 0.6, startPosition - attack);
        animation.TrackInsertKey(positionTrack, 1.2, startPosition);

        // Rotation track
        var rotationTrack = animation.AddTrack(Animation.TrackType.Value);
        animation.TrackSetPath(rotationTrack, ".:rotation");
        animation.TrackSetInterpolationType(rotationTrack, Animation.InterpolationType.Cubic);

        animation.TrackInsertKey(rotationTrack, 0.0, 0.0f);
        animation.TrackInsertKey(rotationTrack, 0.3, 0.3f);
        animation.TrackInsertKey(rotationTrack, 0.6, -0.3f);
        animation.TrackInsertKey(rotationTrack, 1.2, 0.0f);

        var library = context.BodyAnimationPlayer.GetSafeGlobalAnimationLibrary();
        library.AddAnimation("working", animation);
        context.BodyAnimationPlayer.Play("working");
    }

    public void Stop(IAnimationViewContext context)
    {
        context.BodyAnimationPlayer.Stop();
    }
}