namespace LP.Services;

public class AbstractManager<TId, TDescriptor> : IManager<TId, TDescriptor>
    where TId : class
    where TDescriptor : IHasId<TId> {

    private readonly IDictionary<TId, TDescriptor> _delegate = new Dictionary<TId, TDescriptor>();

    public TDescriptor? Find(TId id)
    {
        return _delegate.ContainsKey(id) ? Get(id) : default;
    }

    public TDescriptor Get(TId id) {
        return _delegate[id];
    }

    public IEnumerable<TDescriptor> FindAll() {
        return _delegate.Values;
    }

    public void Register(TDescriptor descriptor) {
        if (!_delegate.TryAdd(descriptor.Id, descriptor))
        {
            throw new ArgumentException($"Descriptor with ID {descriptor.Id} is already registered!");
        }
    }
}