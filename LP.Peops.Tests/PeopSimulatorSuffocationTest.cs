using LP.TestHarness;

namespace LP.Peops.Tests;

[TestFixture]
public partial class PeopSimulatorTest
{
    [Test]
    public void ProgressTime_WithZeroTimePassed_DoesNotChangeSuffocation()
    {
        var (peop, simulator) = CreateBreathingPeop(50f, 2f);
        
        ProgressTime(simulator, peop, 0);

        Assert.That(peop.Suffocation, Is.EqualTo(50f));
    }

    [Test]
    public void ProgressTime_ReducesSuffocationAccordingToDepletionRate()
    {
        var (peop, simulator) = CreateBreathingPeop(50f, 2f);

        ProgressTime(simulator, peop, 5000);

        Assert.That(peop.Suffocation, Is.EqualTo(60f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_UsesDifferentSuffocationRatesForDifferentPeopTypes()
    {
        var (slowPeop, slowDesc) = CreateBreathingPeop(50f, 1f, "slow");
        slowDesc.ProgressTime(slowPeop,10_000);
        
        var (fastPeop, fastDesc) = CreateBreathingPeop(50f, 3f, "fast");
        fastDesc.ProgressTime(fastPeop,10_000);

        Assert.Multiple(() =>
        {
            Assert.That(slowPeop.Suffocation, Is.EqualTo(60f).Within(0.001f));
            Assert.That(fastPeop.Suffocation, Is.EqualTo(80f).Within(0.001f));
        });
    }

    [Test]
    public void ProgressTime_DoesNotIncreaseSuffocationOver100()
    {
        var (peop, simulator) = CreateBreathingPeop(95f, 2f);

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.Suffocation, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_WithZeroSuffocation_KeepsSuffocationAtMax()
    {
        var (peop, simulator) = CreateBreathingPeop(100f, 2f);

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.Suffocation, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_IgnoresPeopsThatCannotBreathe()
    {
        var nonEatingPeop = new TestPeop();
        var (eatingPeop, simulator) = CreateBreathingPeop(50f, 1f, nonEatingPeop.TypeId);

        Assert.DoesNotThrow(() => ProgressTime(simulator, nonEatingPeop, 10_000));
        Assert.DoesNotThrow(() => ProgressTime(simulator, eatingPeop, 10_000));

        Assert.That(eatingPeop.Suffocation, Is.EqualTo(60f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_BreathingWithMultipleCalls_AccumulatesElapsedTime()
    {
        var (peop, simulator) = CreateBreathingPeop(50f, 2f);

        ProgressTime(simulator, peop, 2000);
        ProgressTime(simulator, peop, 3000);
        ProgressTime(simulator, peop, 5000);

        Assert.That(peop.Suffocation, Is.EqualTo(70f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_WithLargeTimePassed_ClampsSuffocationTo100()
    {
        var (peop, simulator) = CreateBreathingPeop(0f, 1f);

        ProgressTime(simulator, peop, 10_000_000);

        Assert.That(peop.Suffocation, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_SuffocationDoesNotChangePeopWorkTime()
    {
        var (peop, simulator) = CreateBreathingPeop(50f, 1f);
        peop.TimeLeftToSimulate = 123;

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(123));
    }

    private (BreathingPeop, PeopSimulator) CreateBreathingPeop(float hunger, float depletionRate, string? typeId = null)
    {
        var usedTypeId = typeId?? Guid.NewGuid().ToString();
        var descriptor = new PeopDescriptor(
            usedTypeId,
            _ => new TestPeop())
        {
            Suffocation = new NeedDescriptor("napping")
            {
                IncrementPerSecond = depletionRate,
            },
        };

        return (new BreathingPeop(usedTypeId, hunger), new PeopSimulator(descriptor));
    }
}
