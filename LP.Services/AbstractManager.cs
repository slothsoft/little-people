namespace LP.Services;

public class AbstractManager<TDescriptor, TId>
    where TDescriptor : IHasId<TId>
    where TId : class {

    private readonly IDictionary<TId, TDescriptor> _delegate = new Dictionary<TId, TDescriptor>();

    public TDescriptor Get(TId id) {
        return _delegate[id];
    }

    public IEnumerable<TDescriptor> FindAll() {
        return _delegate.Values;
    }

    public void Register(TDescriptor descriptor) {
        _delegate[descriptor.Id] = descriptor;
    }
}