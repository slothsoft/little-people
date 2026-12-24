using Godot;

namespace LP.GodotGame.Common.Animations.Impl;

/// <summary>
/// Slowly stretches and squash the body in what looks like breathing idly.
/// </summary>
public class IdleAnimation : IAnimation
{
    public void Start(IAnimationViewContext context)
    {
        var animation = new Animation();
        animation.Length = 5;
        animation.LoopMode = Animation.LoopModeEnum.Linear;

        var track = animation.AddTrack(Animation.TrackType.Value);
        animation.TrackSetInterpolationType(track, Animation.InterpolationType.Cubic);

        animation.TrackSetPath(track, ".:scale");

        // start position
        animation.TrackInsertKey(track, 0.0, Vector2.One);

        // squash
        animation.TrackInsertKey(track, 2, new Vector2(1.08f, 0.92f));

        // stretch
        animation.TrackInsertKey(track, 4, new Vector2(0.94f, 1.06f));

        // back again
        animation.TrackInsertKey(track, 5, Vector2.One);

        var library = context.BodyAnimationPlayer.GetSafeGlobalAnimationLibrary();
        library.AddAnimation("idling", animation);
        context.BodyAnimationPlayer.Play("idling");
    }

    public void Stop(IAnimationViewContext context)
    {
    }
}