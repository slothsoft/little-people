using LP.Constructions.Recipes;

namespace LP.Constructions.Tests.Recipes;

public class ToolMakerTest : AbstractSelectRecipeConstructionTest<ToolMaker> {

    [TestCaseSource(nameof(CreateHatchetData))]
    [TestCaseSource(nameof(CreatePickaxeData))]
    public Task Recipes(ICollection<IResource> inputResources, long time, ICollection<IResource> expectedResources) {
        return TestRecipe(inputResources, time, expectedResources);
    }

    private static IEnumerable<TestCaseData> CreateHatchetData() {
        return CreateSimpleTests(ResourceIds.IdHatchet);
    }

    private static IEnumerable<TestCaseData> CreatePickaxeData() {
        return CreateSimpleTests(ResourceIds.IdPickaxe);
    }

    private static IEnumerable<TestCaseData> CreateSimpleTests(string outputId) {
        yield return CreateSimpleTestCase(0, 0, ToolMaker.TimeForSimpleTool * 10, outputId);
        yield return CreateSimpleTestCase(10, 10, 0, outputId, 0);
        yield return CreateSimpleTestCase(10, 10, ToolMaker.TimeForSimpleTool * 5, outputId, 5);
        yield return CreateSimpleTestCase(3, 10, ToolMaker.TimeForSimpleTool * 5, outputId, 3);
        yield return CreateSimpleTestCase(3, 5, ToolMaker.TimeForSimpleTool * 10, outputId, 3);
        yield return CreateSimpleTestCase(10, 10, ToolMaker.TimeForSimpleTool / 2, outputId, 0);
    }

    // public void Recipes(IEnumerable<IResource> inputResources, long time, ICollection<IResource> expectedResources) {
    public static TestCaseData CreateSimpleTestCase(int branchCount, int stoneCount, long timeForOneExecution, string outputId, int? outputCount = null) {
        outputCount ??= Math.Min(branchCount, stoneCount);
        return new TestCaseData(
            new IResource[] {new Resource(ResourceIds.IdBranch, branchCount), new Resource(ResourceIds.IdStone, stoneCount)},
            timeForOneExecution,
            new IResource[] {
                new Resource(ResourceIds.IdBranch, branchCount - outputCount.Value),
                new Resource(ResourceIds.IdStone, stoneCount - outputCount.Value),
                new Resource(outputId, outputCount.Value),
            }
        );
    }
}