namespace LP.Peops.Tests;

[TestFixture]
public partial class PeopSimulatorTest
{
    // try to make each value unique so that we really see that it's working
    private static readonly NeedDescriptor NeedHunger = new("drinking")
    {
        IncrementPerSecond = 10,
        PassiveIncrementPerSecond = 1,
        RecoveryPerSecond = 20,
        DoSomethingAboutItLimit = 90,
        BackToWorkLimit = 10,
    };
    private static readonly NeedDescriptor NeedFatigue = new("napping")
    {
        IncrementPerSecond = 5,
        PassiveIncrementPerSecond = 2,
        RecoveryPerSecond = 30,
        DoSomethingAboutItLimit = 80,
        BackToWorkLimit = 20,
    };
    
    [Test]
    public void Update_HungerAlreadyCritical_Eats()
    {
        var (peop, simulator) = CreateNeedsPeop(90f, 0f);

        simulator.Update(peop, 4f);

        Assert.Multiple(() =>
        {
            Assert.That(peop.Hunger, Is.EqualTo(10f).Within(0.001f));
            Assert.That(peop.Fatigue, Is.EqualTo(8f).Within(0.001f));
            
            // time spent working: 0 seconds
            Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(0));
        });
    }
    
    [Test]
    public void Update_HungerAlreadyCritical_EatsThenResumesWorking()
    {
        var (peop, simulator) = CreateNeedsPeop(90f, 0f);

        simulator.Update(peop, 5f);

        Assert.Multiple(() =>
        {
            Assert.That(peop.Hunger, Is.EqualTo(20f).Within(0.001f));
            Assert.That(peop.Fatigue, Is.EqualTo(13f).Within(0.001f));
            
            // time spent working: 1 seconds
            Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(1000));
        });
    }
    
    [Test]
    public void Update_HungerReachesLimit_EatsAndThenResumesWorking()
    {
        var (peop, simulator) = CreateNeedsPeop(80f, 0f);

        // Hunger is not critical on start
        // - 1 second passed working => hunger 90f (CRITICAL)
        // - 4 seconds passed eating => hunger 10f (fine again)
        // - 1 second passed working => hunger 20f
        // in the same time, fatique is increased by working 2 seconds * 5 + passive 4 seconds * 2
        simulator.Update(peop, 6f);

        Assert.Multiple(() =>
        {
            Assert.That(peop.Hunger, Is.EqualTo(20f).Within(0.001f));
            Assert.That(peop.Fatigue, Is.EqualTo(18f).Within(0.001f));
            
            // time spent working: 2 seconds
            Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(2000));
        });
    }

    [Test]
    public void Update_FatigueAlreadyCritical_Sleeps()
    {
        var (peop, simulator) = CreateNeedsPeop(0f, 80f);

        simulator.Update(peop, 2f);

        Assert.Multiple(() =>
        {
            Assert.That(peop.Hunger, Is.EqualTo(2f).Within(0.001f));
            Assert.That(peop.Fatigue, Is.EqualTo(20f).Within(0.001f));
            
            // time spent working: 0 seconds
            Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(0));
        });
    }
    
    [Test]
    public void Update_FatigueAlreadyCritical_SleepsThenResumesWorking()
    {
        var (peop, simulator) = CreateNeedsPeop(0f, 80f);

        simulator.Update(peop, 3f);

        Assert.Multiple(() =>
        {
            Assert.That(peop.Hunger, Is.EqualTo(12f).Within(0.001f));
            Assert.That(peop.Fatigue, Is.EqualTo(25f).Within(0.001f));
            
            // time spent working: 1 seconds
            Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(1000));
        });
    }

    [Test]
    public void Update_FatigueReachesLimit_SleepsAndThenResumesWorking()
    {
        var (peop, simulator) = CreateNeedsPeop(0f, 70f);

        // Fatigue is not critical on start
        // - 2 second passed working => fatigue 80f (CRITICAL)
        // - 2 seconds passed sleeping => fatigue 20f (fine again)
        // - 2 second passed working => fatigue 30f
        // in the same time, hunger is increased by working 4 seconds * 10 + passive 2 seconds * 1
        simulator.Update(peop, 6f);

        Assert.Multiple(() =>
        {
            Assert.That(peop.Hunger, Is.EqualTo(42f).Within(0.001f));
            Assert.That(peop.Fatigue, Is.EqualTo(30f).Within(0.001f));
            
            // time spent working: 4 seconds
            Assert.That(peop.TimeLeftToSimulate, Is.EqualTo(4000));
        });
    }
    
    private static (NeedsPeop, PeopSimulator) CreateNeedsPeop(
        float hunger,
        float fatigue)
    {

        var typeId = Guid.NewGuid().ToString();

        var descriptor = new PeopDescriptor(typeId, _ => new TestPeop())
        {
            Hunger = NeedHunger,
            Fatigue = NeedFatigue,
        };

        return (new NeedsPeop(typeId, hunger, fatigue), new PeopSimulator(descriptor));
    }

    private record NeedsPeop(
        string TypeId,
        float Hunger,
        float Fatigue)
        : TestPeop(TypeId: TypeId), ICanEat, ICanSleep
    {
        public string CurrentState { get; set; } = PeopSimulator.StateWorking;
        public float Hunger { get; set; } = Hunger;
        public float Fatigue { get; set; } = Fatigue;
    }
}