namespace LP.Peops.Tests;

[TestFixture]
public partial class PeopSimulatorTest
{
    [Test]
    public void ProgressTime_WithZeroTimePassed_DoesNotChangeFatigue()
    {
        var (peop, simulator) = CreateSleepyPeop(50f, 2f);
        
        ProgressTime(simulator, peop, 0);

        Assert.That(peop.Fatigue, Is.EqualTo(50f));
    }

    [Test]
    public void ProgressTime_ReducesFatigueAccordingToDepletionRate()
    {
        var (peop, simulator) = CreateSleepyPeop(50f, 2f);

        ProgressTime(simulator, peop, 5000);

        Assert.That(peop.Fatigue, Is.EqualTo(60f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_UsesDifferentFatigueRatesForDifferentPeopTypes()
    {
        var (slowPeop, slowDesc) = CreateSleepyPeop(50f, 1f, "slow");
        slowDesc.ProgressTime(slowPeop,10_000);
        
        var (fastPeop, fastDesc) = CreateSleepyPeop(50f, 3f, "fast");
        fastDesc.ProgressTime(fastPeop,10_000);

        Assert.Multiple(() =>
        {
            Assert.That(slowPeop.Fatigue, Is.EqualTo(60f).Within(0.001f));
            Assert.That(fastPeop.Fatigue, Is.EqualTo(80f).Within(0.001f));
        });
    }

    [Test]
    public void ProgressTime_DoesNotIncreaseFatigueOver100()
    {
        var (peop, simulator) = CreateSleepyPeop(95f, 2f);

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.Fatigue, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_WithZeroFatigue_KeepsFatigueAtMax()
    {
        var (peop, simulator) = CreateSleepyPeop(100f, 2f);

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.Fatigue, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_IgnoresPeopsThatCannotSleep()
    {
        var nonEatingPeop = new TestPeop();
        var (eatingPeop, simulator) = CreateSleepyPeop(50f, 1f, nonEatingPeop.TypeId);

        Assert.DoesNotThrow(() => ProgressTime(simulator, nonEatingPeop, 10_000));
        Assert.DoesNotThrow(() => ProgressTime(simulator, eatingPeop, 10_000));

        Assert.That(eatingPeop.Fatigue, Is.EqualTo(60f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_SleepyWithMultipleCalls_AccumulatesElapsedTime()
    {
        var (peop, simulator) = CreateSleepyPeop(50f, 2f);

        ProgressTime(simulator, peop, 2000);
        ProgressTime(simulator, peop, 3000);
        ProgressTime(simulator, peop, 5000);

        Assert.That(peop.Fatigue, Is.EqualTo(70f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_WithLargeTimePassed_ClampsFatigueTo100()
    {
        var (peop, simulator) = CreateSleepyPeop(0f, 1f);

        ProgressTime(simulator, peop, 10_000_000);

        Assert.That(peop.Fatigue, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_FatigueDoesNotChangePeopWorkTime()
    {
        var (peop, simulator) = CreateSleepyPeop(50f, 1f);
        peop.TimeLeftToSimulate = 123;

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(123));
    }

    private (SleepyPeop, PeopSimulator) CreateSleepyPeop(float hunger, float depletionRate, string? typeId = null)
    {
        var usedTypeId = typeId?? Guid.NewGuid().ToString();
        var descriptor = new PeopDescriptor(
            usedTypeId,
            _ => new TestPeop())
        {
            Fatigue = new NeedDescriptor("napping")
            {
                IncrementPerSecond = depletionRate,
            },
        };

        return (new SleepyPeop(usedTypeId, hunger), new PeopSimulator(descriptor));
    }

    private record SleepyPeop(string TypeId, float Fatigue) : TestPeop(TypeId: TypeId), ICanSleep
    {
        public string CurrentState { get; set; } = PeopSimulator.StateWorking;
        public float Fatigue { get; set; } = Fatigue;
    }
}
