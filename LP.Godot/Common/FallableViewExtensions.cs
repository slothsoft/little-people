namespace LP.GodotGame.Common;

public static class FallableViewExtensions
{
    public static void DestroyIfFallsBelow(this FallableView view, Func<float?> maxY)
    {
        view.OnProcess += (_, _) =>
        {
            var y = maxY();
            if (y is not null && view.Position.Y > y)
            {
                view.Destroy();
            }
        };
    }
}