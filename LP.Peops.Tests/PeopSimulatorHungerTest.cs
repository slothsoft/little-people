namespace LP.Peops.Tests;

[TestFixture]
public partial class PeopSimulatorTest
{
    [Test]
    public void ProgressTime_WithZeroTimePassed_DoesNotChangeHunger()
    {
        var (peop, simulator) = CreateHungryPeop(50f, 2f);
        
        ProgressTime(simulator, peop, 0);

        Assert.That(peop.Hunger, Is.EqualTo(50f));
    }

    [Test]
    public void ProgressTime_ReducesHungerAccordingToDepletionRate()
    {
        var (peop, simulator) = CreateHungryPeop(50f, 2f);

        ProgressTime(simulator, peop, 5000);

        Assert.That(peop.Hunger, Is.EqualTo(60f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_UsesDifferentHungerRatesForDifferentPeopTypes()
    {
        var (slowPeop, slowDesc) = CreateHungryPeop(50f, 1f, "slow");
        slowDesc.ProgressTime(slowPeop, 10_000);
        
        var (fastPeop, fastDesc) = CreateHungryPeop(50f, 3f, "fast");
        fastDesc.ProgressTime(fastPeop, 10_000);

        Assert.Multiple(() =>
        {
            Assert.That(slowPeop.Hunger, Is.EqualTo(60f).Within(0.001f));
            Assert.That(fastPeop.Hunger, Is.EqualTo(80f).Within(0.001f));
        });
    }

    [Test]
    public void ProgressTime_DoesNotIncreaseHungerOver100()
    {
        var (peop, simulator) = CreateHungryPeop(95f, 2f);

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.Hunger, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_WithZeroHunger_KeepsHungerAtMax()
    {
        var (peop, simulator) = CreateHungryPeop(100f, 2f);

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.Hunger, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_IgnoresPeopsThatCannotEat()
    {
        var nonEatingPeop = new TestPeop();
        var (eatingPeop, simulator) = CreateHungryPeop(50f, 1f, nonEatingPeop.TypeId);

        Assert.DoesNotThrow(() => ProgressTime(simulator, nonEatingPeop, 10_000));
        Assert.DoesNotThrow(() => ProgressTime(simulator, eatingPeop, 10_000));

        Assert.That(eatingPeop.Hunger, Is.EqualTo(60f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_HungryWithMultipleCalls_AccumulatesElapsedTime()
    {
        var (peop, simulator) = CreateHungryPeop(50f, 2f);

        ProgressTime(simulator, peop, 2000);
        ProgressTime(simulator, peop, 3000);
        ProgressTime(simulator, peop, 5000);

        Assert.That(peop.Hunger, Is.EqualTo(70f).Within(0.001f));
    }

    [Test]
    public void ProgressTime_WithLargeTimePassed_ClampsHungerTo100()
    {
        var (peop, simulator) = CreateHungryPeop(0f, 1f);

        ProgressTime(simulator, peop, 10_000_000);

        Assert.That(peop.Hunger, Is.EqualTo(100f));
    }

    [Test]
    public void ProgressTime_HungryDoesNotChangePeopWorkTime()
    {
        var (peop, simulator) = CreateHungryPeop(50f, 1f);
        peop.TimeLeftToSimulate = 123;

        ProgressTime(simulator, peop, 10_000);

        Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(123));
    }

    private (HungryPeop, PeopSimulator) CreateHungryPeop(float hunger, float depletionRate, string? typeId = null)
    {
        var usedTypeId = typeId?? Guid.NewGuid().ToString();
        var descriptor = new PeopDescriptor(
            usedTypeId,
            _ => new TestPeop())
        {
            Hunger = new NeedDescriptor("drinking")
            {
                IncrementPerSecond = depletionRate,
            },
        };

        return (new HungryPeop(usedTypeId, hunger), new PeopSimulator(descriptor));
    }

    private record HungryPeop(string TypeId, float Hunger) : TestPeop(TypeId: TypeId), ICanEat
    {
        public string CurrentState { get; set; } = PeopSimulator.StateWorking;
        public float Hunger { get; set; } = Hunger;
    }
}
