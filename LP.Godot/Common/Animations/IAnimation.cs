namespace LP.GodotGame.Common.Animations;

public interface IAnimation
{
    void Start(IAnimationViewContext context);
    void Stop(IAnimationViewContext context);
}