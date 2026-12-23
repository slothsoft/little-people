namespace LP.GodotGame.Common.Animations;

public interface IAnimation
{
    void Initialize(AnimationViewContext context);
    void Start();
    void Stop();
}