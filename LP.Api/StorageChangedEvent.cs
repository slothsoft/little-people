namespace LP;

public class StorageChangedEvent(params string[] ids) : EventArgs
{
    public IReadOnlyCollection<string> Ids { get; } = ids;
}