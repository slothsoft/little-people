namespace LP.GodotGame.Common.Hud.Table;

public class ChangedEvent : EventArgs;

public class ChangedEvent<TElement>(params TElement[] elements): ChangedEvent {
    public IReadOnlyCollection<TElement> Elements { get; } = elements;
}