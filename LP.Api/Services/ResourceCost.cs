namespace LP;

public class ResourceCost(IDictionary<string, int> fixResourceCost) : IResourceCost
{
    public bool CanBuild(IEnumerable<IConstruction> _) => fixResourceCost.Count > 0;
    public IDictionary<string, int> CalculateResourceCosts(IEnumerable<IConstruction> _) => fixResourceCost;
}