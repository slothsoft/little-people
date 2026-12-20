using LP.Constructions.Recipes;
using LP.TestHarness;
using LP.Utils;

namespace LP.Constructions.Tests.Recipes;

public abstract class AbstractSelectRecipeConstructionTest<TConstruction> : IUpdateContext
    where TConstruction : AbstractSelectRecipeConstruction, new() {
    
    public ILogger Logger { get; } = new ConsoleLogger();
    public IEnumerable<IConstruction> GameObjects { get; }
    public IPlayer Player { get; } = new Player();
    public TConstruction ClassUnderTest;
    public IGameSettings GameSettings { get; } = new GameSettings();

    public AbstractSelectRecipeConstructionTest() {
        ClassUnderTest = new TConstruction();
        GameObjects = [ClassUnderTest];
    }

    [Test]
    public void BeforeUpdate_Empty() {
        ClassUnderTest = new TConstruction();
        ClassUnderTest.People.Add(new TestPeop());

        Assert.That(ClassUnderTest.Inventory, Is.Empty);
    }

    [Test]
    public async Task UpdateZero_Empty() {
        ClassUnderTest = new TConstruction();
        ClassUnderTest.People.Add(new TestPeop());

        await ClassUnderTest.UpdateAsync(0);

        Assert.That(ClassUnderTest.Inventory, Is.Empty);
    }

    protected async Task TestRecipe(ICollection<IResource> inputResources, long time, ICollection<IResource> expectedResources) {
        ClassUnderTest = new TConstruction();
        ClassUnderTest.People.Add(new TestPeop());

        // set correct recipe
        var inputIds = inputResources.Select(r => r.Id).ToArray();
        var outputId = expectedResources.Single(r => !inputIds.Contains(r.Id)).Id;
        var selectedRecipe = ClassUnderTest.Recipes.Single(r => r.OutputResources.ContainsKey(outputId));
        ClassUnderTest.SelectedRecipeIndex = Array.IndexOf(ClassUnderTest.Recipes, selectedRecipe);
        Console.WriteLine(string.Join(", ", inputResources.Select(r => $"{r.Count}x{r.Id}")) +
                          $" => {expectedResources.Single(r => r.Id == outputId).Count}x{outputId} in {time}ms: {ClassUnderTest.SelectedRecipeIndex} recipe selected");

        // add inventory
        ClassUnderTest.Inventory.Clear();
        ClassUnderTest.Inventory.AddRange(inputResources);

        await ClassUnderTest.UpdateAsync(this, time);

        // check inventory
        Assert.Multiple(() => {
            foreach (var expectedResource in expectedResources) {
                var actualResource = ClassUnderTest.Inventory.CountElements(expectedResource.Id);

                Assert.That(actualResource,
                    Is.EqualTo(expectedResource.Count),
                    () => $"{expectedResource.Id}: {expectedResource.Count} expected, {actualResource} found");
            }

            foreach (var expectedResource in ClassUnderTest.Inventory.Where(r => expectedResources.All(e => e.Id != r.Id))) {
                Assert.Fail($"{expectedResource} was present, but not expected");
            }
        });
    }
    
    public PeopDescriptor GetPeopDescriptor(string id)
    {
        Assert.Fail("Should never have been called!");
        throw new Exception();
    }
}