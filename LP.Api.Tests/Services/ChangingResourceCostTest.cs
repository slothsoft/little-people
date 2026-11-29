using LP.TestHarness;

namespace LP.Api.Tests.Services;

public class ChangingResourceCostTest
{
    private readonly ChangingResourceCost<TestConstruction> _classUnderTest = new(new Dictionary<int, IDictionary<string, int>>
        {
            {
                0, new Dictionary<string, int>
                {
                    { "zero", 0 },
                }
            },
            {
                1, new Dictionary<string, int>
                {
                    { "one", 1 },
                }
            },
            {
                3, new Dictionary<string, int>
                {
                    { "three", 3 },
                }
            },
            {
                5, new Dictionary<string, int>()
            },
        });

    [Test]
    [TestCase(0, "zero")]
    [TestCase(1, "one")]
    [TestCase(2, "one")]
    [TestCase(3, "three")]
    [TestCase(4, "three")]
    public void CalculateResourceCosts(int constructionCount, string expectedResource)
    {
        var constructions = Enumerable.Repeat(new TestConstruction(), constructionCount).ToArray();
        
        var canBuild = _classUnderTest.CanBuild(constructions);
        Assert.That(canBuild, Is.True);
        
        var actualResources = _classUnderTest.CalculateResourceCosts(constructions);

        Assert.That(actualResources, Has.Count.EqualTo(1));
        Assert.That(actualResources.Keys.Single(), Is.EqualTo(expectedResource));
    }
    
    [Test]
    public void CalculateResourceCostsPreventsBuild()
    {
        var constructions = Enumerable.Repeat(new TestConstruction(), 5).ToArray();
        
        var canBuild = _classUnderTest.CanBuild(constructions);
        Assert.That(canBuild, Is.False);
        
        var actualResources = _classUnderTest.CalculateResourceCosts(constructions);

        Assert.That(actualResources, Has.Count.EqualTo(0));
    }
}