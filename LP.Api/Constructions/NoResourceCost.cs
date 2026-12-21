using System.Collections.Concurrent;

namespace LP;

public class NoResourceCost : IResourceCost
{
    public bool CanBuild(IEnumerable<IConstruction> _) => true;
    public IDictionary<string, int> CalculateResourceCosts(IEnumerable<IConstruction> _) => new ConcurrentDictionary<string, int>();
}