namespace LP.Services;

public abstract class AbstractGameComponent : IGameComponent
{
    public abstract string Id { get; }
    public abstract ICollection<string> DependsOnExtensions { get; }

    public virtual void RegisterConstructions(IConstructionRegistry constructionRegistry)
    {
        // noop
    }

    public virtual void RegisterPeops(IPeopRegistry peopsRegistry)
    {
        // noop
    }

    public virtual void RegisterServices(IServiceManager serviceManager)
    {
        // noop
    }
}