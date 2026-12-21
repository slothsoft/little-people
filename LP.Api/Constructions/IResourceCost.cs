namespace LP;

public interface IResourceCost
{
    bool CanBuild(IEnumerable<IConstruction> builtConstructions);
    
    IDictionary<string, int> CalculateResourceCosts(IEnumerable<IConstruction> builtConstructions);
}
