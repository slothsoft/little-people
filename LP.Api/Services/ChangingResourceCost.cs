namespace LP;

public class ChangingResourceCost<TConstruction>(IDictionary<int, IDictionary<string, int>> countToCosts) : IResourceCost
{
    public bool CanBuild(IEnumerable<IConstruction> builtConstructions)
    {
        return CalculateResourceCosts(builtConstructions).Count > 0;
    }

    public IDictionary<string, int> CalculateResourceCosts(IEnumerable<IConstruction> builtConstructions)
    {
        return CalculateResourceCosts(builtConstructions.Count(c => c is TConstruction));
    }

    private IDictionary<string, int> CalculateResourceCosts(int constructionCount)
    {
        do
        {
            if (countToCosts.TryGetValue(constructionCount, out var costs))
            {
                return costs;
            }
        } while (constructionCount-- >= 0);
        
        return new Dictionary<string, int>();
    }
}