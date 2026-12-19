namespace LP.Peops.Tests;

[TestFixture]
public class PeopSimulatorHungerTest
{
    private PeopSimulator _simulator = null!;

    [SetUp]
    public void SetUp()
    {
        _simulator = new PeopSimulator();
    }

    [Test]
    public async Task UpdateAsync_WithZeroTimePassed_DoesNotChangeHunger()
    {
        var (peop, descriptor) = CreateHungryPeop(50f, 2f);
        
        await _simulator.UpdateAsync(peop, descriptor, 0f);

        Assert.That(peop.Hunger, Is.EqualTo(50f));
    }

    [Test]
    public async Task UpdateAsync_ReducesHungerAccordingToDepletionRate()
    {
        var (peop, descriptor) = CreateHungryPeop(50f, 2f);

        await _simulator.UpdateAsync(peop, descriptor, 5f);

        Assert.That(peop.Hunger, Is.EqualTo(60f).Within(0.001f));
    }

    [Test]
    public async Task UpdateAsync_UsesDifferentDepletionRatesForDifferentPeopTypes()
    {
        var (slowPeop, slowDesc) = CreateHungryPeop(50f, 1f, "slow");
        var (fastPeop, fastDesc) = CreateHungryPeop(50f, 3f, "fast");

        await _simulator.UpdateAsync(slowPeop, slowDesc,10f);
        await _simulator.UpdateAsync(fastPeop, fastDesc,10f);

        Assert.Multiple(() =>
        {
            Assert.That(slowPeop.Hunger, Is.EqualTo(60f).Within(0.001f));
            Assert.That(fastPeop.Hunger, Is.EqualTo(80f).Within(0.001f));
        });
    }

    [Test]
    public async Task UpdateAsync_DoesNotIncreaseHungerOver100()
    {
        var (peop, descriptor) = CreateHungryPeop(95f, 2f);

        await _simulator.UpdateAsync(peop, descriptor, 10f);

        Assert.That(peop.Hunger, Is.EqualTo(100f));
    }

    [Test]
    public async Task UpdateAsync_WithZeroHunger_KeepsHungerAtMax()
    {
        var (peop, descriptor) = CreateHungryPeop(100f, 2f);

        await _simulator.UpdateAsync(peop, descriptor, 10f);

        Assert.That(peop.Hunger, Is.EqualTo(100f));
    }

    [Test]
    public Task UpdateAsync_IgnoresPeopsThatCannotEat()
    {
        var nonEatingPeop = new TestPeop();
        var (eatingPeop, descriptor) = CreateHungryPeop(50f, 1f, nonEatingPeop.TypeId);

        Assert.DoesNotThrowAsync(async () => await _simulator.UpdateAsync(nonEatingPeop, descriptor, 10f));
        Assert.DoesNotThrowAsync(async () => await _simulator.UpdateAsync(eatingPeop, descriptor, 10f));

        Assert.That(eatingPeop.Hunger, Is.EqualTo(60f).Within(0.001f));
        return Task.CompletedTask;
    }

    [Test]
    public async Task UpdateAsync_WithMultipleCalls_AccumulatesElapsedTime()
    {
        var (peop, descriptor) = CreateHungryPeop(50f, 2f);

        await _simulator.UpdateAsync(peop, descriptor, 2f);
        await _simulator.UpdateAsync(peop, descriptor, 3f);
        await _simulator.UpdateAsync(peop, descriptor, 5f);

        Assert.That(peop.Hunger, Is.EqualTo(70f).Within(0.001f));
    }

    [Test]
    public async Task UpdateAsync_WithLargeTimePassed_ClampsHungerTo100()
    {
        var (peop, descriptor) = CreateHungryPeop(0f, 1f);

        await _simulator.UpdateAsync(peop, descriptor, 10000f);

        Assert.That(peop.Hunger, Is.EqualTo(100f));
    }

    [Test]
    public async Task UpdateAsync_DoesNotChangePeopWorkTime()
    {
        var (peop, descriptor) = CreateHungryPeop(50f, 1f);
        peop.TimeLeftToSimulate = 123;

        await _simulator.UpdateAsync(peop, descriptor, 10f);

        Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(123));
    }

    private (HungryPeop, PeopDescriptor) CreateHungryPeop(float hunger, float depletionRate, string? typeId = null)
    {
        var usedTypeId = typeId?? Guid.NewGuid().ToString();
        var descriptor = new PeopDescriptor(
            usedTypeId,
            _ => new TestPeop())
        {
            HungerIncrementPerSecond = depletionRate
        };

        return (new HungryPeop(usedTypeId, hunger), descriptor);
    }

    private record HungryPeop(string TypeId, float Hunger) : TestPeop(TypeId: TypeId), ICanEat
    {
        public float Hunger { get; set; } = Hunger;
    }
}
