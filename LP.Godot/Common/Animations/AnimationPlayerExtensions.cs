using Godot;

namespace LP.GodotGame.Common.Animations;

public static class AnimationPlayerExtensions
{
    public static AnimationLibrary GetSafeGlobalAnimationLibrary(this AnimationPlayer animationPlayer)
    {
        if (animationPlayer.HasAnimationLibrary(string.Empty))
        {
            return animationPlayer.GetAnimationLibrary(string.Empty);
        }

        var library = new AnimationLibrary();
        animationPlayer.AddAnimationLibrary(string.Empty, library);

        return library;
    }
}