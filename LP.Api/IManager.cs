namespace LP;

/// <summary>
/// A service that only provides some descriptions. Combine with IRegistry to register stuff. 
/// </summary>
/// <typeparam name="TId"></typeparam>
/// <typeparam name="TDescriptor"></typeparam>
public interface IProvider<TId, TDescriptor> 
{
    TDescriptor Get(TId id);
    TDescriptor? Find(TId id);
    IEnumerable<TDescriptor> FindAll();
}

/// <summary>
/// A service that can only be used to register some descriptors. Combine with IProvider to give these out again. 
/// </summary>
/// <typeparam name="TId"></typeparam>
/// <typeparam name="TDescriptor"></typeparam>
public interface IRegistry<TId, TDescriptor> 
    where TId : class
    where TDescriptor : IHasId<TId> 
{
    void Register(TDescriptor descriptor);
}

/// <summary>
/// A general purpose service. 
/// </summary>
/// <typeparam name="TId"></typeparam>
/// <typeparam name="TDescriptor"></typeparam>
public interface IManager<TId, TDescriptor> : IProvider<TId, TDescriptor>, IRegistry<TId, TDescriptor> 
    where TId : class
    where TDescriptor : IHasId<TId>
{
    
}