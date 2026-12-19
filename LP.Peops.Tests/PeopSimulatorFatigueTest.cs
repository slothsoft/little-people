namespace LP.Peops.Tests;

[TestFixture]
public partial class PeopSimulatorTest
{
    [Test]
    public async Task UpdateAsync_WithZeroTimePassed_DoesNotChangeFatigue()
    {
        var (peop, descriptor) = CreateSleepyPeop(50f, 2f);
        
        await _simulator.UpdateAsync(peop, descriptor, 0f);

        Assert.That(peop.Fatigue, Is.EqualTo(50f));
    }

    [Test]
    public async Task UpdateAsync_ReducesFatigueAccordingToDepletionRate()
    {
        var (peop, descriptor) = CreateSleepyPeop(50f, 2f);

        await _simulator.UpdateAsync(peop, descriptor, 5f);

        Assert.That(peop.Fatigue, Is.EqualTo(60f).Within(0.001f));
    }

    [Test]
    public async Task UpdateAsync_UsesDifferentFatigueRatesForDifferentPeopTypes()
    {
        var (slowPeop, slowDesc) = CreateSleepyPeop(50f, 1f, "slow");
        var (fastPeop, fastDesc) = CreateSleepyPeop(50f, 3f, "fast");

        await _simulator.UpdateAsync(slowPeop, slowDesc,10f);
        await _simulator.UpdateAsync(fastPeop, fastDesc,10f);

        Assert.Multiple(() =>
        {
            Assert.That(slowPeop.Fatigue, Is.EqualTo(60f).Within(0.001f));
            Assert.That(fastPeop.Fatigue, Is.EqualTo(80f).Within(0.001f));
        });
    }

    [Test]
    public async Task UpdateAsync_DoesNotIncreaseFatigueOver100()
    {
        var (peop, descriptor) = CreateSleepyPeop(95f, 2f);

        await _simulator.UpdateAsync(peop, descriptor, 10f);

        Assert.That(peop.Fatigue, Is.EqualTo(100f));
    }

    [Test]
    public async Task UpdateAsync_WithZeroFatigue_KeepsFatigueAtMax()
    {
        var (peop, descriptor) = CreateSleepyPeop(100f, 2f);

        await _simulator.UpdateAsync(peop, descriptor, 10f);

        Assert.That(peop.Fatigue, Is.EqualTo(100f));
    }

    [Test]
    public Task UpdateAsync_IgnoresPeopsThatCannotSleep()
    {
        var nonEatingPeop = new TestPeop();
        var (eatingPeop, descriptor) = CreateSleepyPeop(50f, 1f, nonEatingPeop.TypeId);

        Assert.DoesNotThrowAsync(async () => await _simulator.UpdateAsync(nonEatingPeop, descriptor, 10f));
        Assert.DoesNotThrowAsync(async () => await _simulator.UpdateAsync(eatingPeop, descriptor, 10f));

        Assert.That(eatingPeop.Fatigue, Is.EqualTo(60f).Within(0.001f));
        return Task.CompletedTask;
    }

    [Test]
    public async Task UpdateAsync_SleepyWithMultipleCalls_AccumulatesElapsedTime()
    {
        var (peop, descriptor) = CreateSleepyPeop(50f, 2f);

        await _simulator.UpdateAsync(peop, descriptor, 2f);
        await _simulator.UpdateAsync(peop, descriptor, 3f);
        await _simulator.UpdateAsync(peop, descriptor, 5f);

        Assert.That(peop.Fatigue, Is.EqualTo(70f).Within(0.001f));
    }

    [Test]
    public async Task UpdateAsync_WithLargeTimePassed_ClampsFatigueTo100()
    {
        var (peop, descriptor) = CreateSleepyPeop(0f, 1f);

        await _simulator.UpdateAsync(peop, descriptor, 10000f);

        Assert.That(peop.Fatigue, Is.EqualTo(100f));
    }

    [Test]
    public async Task UpdateAsync_FatigueDoesNotChangePeopWorkTime()
    {
        var (peop, descriptor) = CreateSleepyPeop(50f, 1f);
        peop.TimeLeftToSimulate = 123;

        await _simulator.UpdateAsync(peop, descriptor, 10f);

        Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(123));
    }

    private (SleepyPeop, PeopDescriptor) CreateSleepyPeop(float hunger, float depletionRate, string? typeId = null)
    {
        var usedTypeId = typeId?? Guid.NewGuid().ToString();
        var descriptor = new PeopDescriptor(
            usedTypeId,
            _ => new TestPeop())
        {
            FatigueIncrementPerSecond = depletionRate
        };

        return (new SleepyPeop(usedTypeId, hunger), descriptor);
    }

    private record SleepyPeop(string TypeId, float Fatigue) : TestPeop(TypeId: TypeId), ICanSleep
    {
        public float Fatigue { get; set; } = Fatigue;
    }
}
