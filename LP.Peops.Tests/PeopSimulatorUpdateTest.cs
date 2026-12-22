
using LP.TestHarness;
using LP.Utils;

namespace LP.Peops.Tests;

[TestFixture]
public class PeopSimulatorUpdateTest
{
    // this need has 2 seconds of work and 1 second of recovery
    // it does not change while recovering other needs, which makes it easier to calculate
    private static NeedDescriptor CreateEasyNeed(string recoveryState) => new(recoveryState)
    {
        IncrementPerSecond = 10,
        PassiveIncrementPerSecond = 0,
        RecoveryPerSecond = 20,
        DoSomethingAboutItLimit = 30,
        BackToWorkLimit = 10,
    };
    
    [Test]
    [TestCase(1)]
    [TestCase(10)]
    [TestCase(100)]
    [TestCase(1000)]
    [TestCase(3750)] // 16 frames per second
    [TestCase(10_000)]
    [TestCase(60_000)]
    public async Task SimulatesHungerOverTime(int inSteps)
    {
        const long simulationTimeInMs = 60_000;
        const long expectedWorkingTimeInMs = 40_000;

        var typeId = Guid.NewGuid().ToString();

        var peop = new Peop(TypeId: typeId)
        {
            Hunger = 10,
        };

        var descriptor = new PeopDescriptor(typeId, _ => peop)
        {
            Hunger = CreateEasyNeed("eating"),
            Fatigue = NeedDescriptor.NoNeed("sleeping"),
        };

        long actualWorkingTimeInMs = 0;

        var construction = new TestConstruction(updateMethod: (self, _, _) =>
        {
            // The peop has already simulated its needs at this point.
            // TimeLeftToSimulate contains the remaining working time.
            actualWorkingTimeInMs += self.People.Sum(p => p.TimeLeftToSimulate ?? 0);
        });

        construction.People.Add(peop);

        var gameObjects = new List<IConstruction> { construction };
        var innerContext = new TestUpdateContext(gameObjects, new Player());
        var context = new PeopDescriptorUpdateContext(innerContext, descriptor);

        var stepTimeInMs = simulationTimeInMs / inSteps;
        Assert.That(stepTimeInMs * inSteps, Is.EqualTo(simulationTimeInMs), () => "To get the exact same result, there shouldn't be rounding errors.");

        for (var i = 0; i < inSteps; i++)
        {
            await gameObjects.UpdateAsync(context, stepTimeInMs);   
        }

        Assert.Multiple(() =>
        {
            Assert.That(peop.CurrentState, Is.EqualTo("working"));
            Assert.That(peop.Hunger, Is.EqualTo(10).Within(0.005f));
            Assert.That(actualWorkingTimeInMs, Is.EqualTo(expectedWorkingTimeInMs));
            Assert.That(peop.TimeLeftToSimulate, Is.Null);
        });
    }
    
    [Test]
    [TestCase(1)]
    [TestCase(10)]
    [TestCase(100)]
    [TestCase(1000)]
    [TestCase(3750)] // 16 frames per second
    [TestCase(10_000)]
    [TestCase(90_000)]
    public async Task SimulatesFatigueOverTime(int inSteps)
    {
        const long simulationTimeInMs = 90_000;
        const long expectedWorkingTimeInMs = 60_000;

        var typeId = Guid.NewGuid().ToString();

        var peop = new Peop(TypeId: typeId)
        {
            Fatigue = 10,
        };

        var descriptor = new PeopDescriptor(typeId, _ => peop)
        {
            Hunger = NeedDescriptor.NoNeed("eating"),
            Fatigue = CreateEasyNeed("sleeping"),
        };

        long actualWorkingTimeInMs = 0;

        var construction = new TestConstruction(updateMethod: (self, _, _) =>
        {
            // The peop has already simulated its needs at this point.
            // TimeLeftToSimulate contains the remaining working time.
            actualWorkingTimeInMs += self.People.Sum(p => p.TimeLeftToSimulate ?? 0);
        });

        construction.People.Add(peop);

        var gameObjects = new List<IConstruction> { construction };
        var innerContext = new TestUpdateContext(gameObjects, new Player());
        var context = new PeopDescriptorUpdateContext(innerContext, descriptor);

        var stepTimeInMs = simulationTimeInMs / inSteps;
        Assert.That(stepTimeInMs * inSteps, Is.EqualTo(simulationTimeInMs), () => "To get the exact same result, there shouldn't be rounding errors.");

        for (var i = 0; i < inSteps; i++)
        {
            await gameObjects.UpdateAsync(context, stepTimeInMs);   
        }

        Assert.Multiple(() =>
        {
            Assert.That(peop.CurrentState, Is.EqualTo("working"));
            Assert.That(peop.Fatigue, Is.EqualTo(10).Within(0.005f));
            Assert.That(actualWorkingTimeInMs, Is.EqualTo(expectedWorkingTimeInMs));
            Assert.That(peop.TimeLeftToSimulate, Is.Null);
        });
    }
    
    [Test]
    [TestCase(1)]
    [TestCase(10)]
    [TestCase(100)]
    [TestCase(1000)]
    [TestCase(3750)] // 16 frames per second
    [TestCase(10_000)]
    [TestCase(60_000)]
    public async Task SimulatesSuffocationOverTime(int inSteps)
    {
        const long simulationTimeInMs = 60_000;
        const long expectedWorkingTimeInMs = 40_000;

        var typeId = Guid.NewGuid().ToString();

        var peop = new Peop(TypeId: typeId)
        {
            Suffocation = 10,
        };

        var descriptor = new PeopDescriptor(typeId, _ => peop)
        {
            Suffocation = CreateEasyNeed("eating"),
            Fatigue = NeedDescriptor.NoNeed("napping"),
            Hunger = NeedDescriptor.NoNeed("nom-noming"),
        };

        long actualWorkingTimeInMs = 0;

        var construction = new TestConstruction(updateMethod: (self, _, _) =>
        {
            // The peop has already simulated its needs at this point.
            // TimeLeftToSimulate contains the remaining working time.
            actualWorkingTimeInMs += self.People.Sum(p => p.TimeLeftToSimulate ?? 0);
        });

        construction.People.Add(peop);

        var gameObjects = new List<IConstruction> { construction };
        var innerContext = new TestUpdateContext(gameObjects, new Player());
        var context = new PeopDescriptorUpdateContext(innerContext, descriptor);

        var stepTimeInMs = simulationTimeInMs / inSteps;
        Assert.That(stepTimeInMs * inSteps, Is.EqualTo(simulationTimeInMs), () => "To get the exact same result, there shouldn't be rounding errors.");

        for (var i = 0; i < inSteps; i++)
        {
            await gameObjects.UpdateAsync(context, stepTimeInMs);   
        }

        Assert.Multiple(() =>
        {
            Assert.That(peop.CurrentState, Is.EqualTo("working"));
            Assert.That(peop.Suffocation, Is.EqualTo(10).Within(0.005f));
            Assert.That(actualWorkingTimeInMs, Is.EqualTo(expectedWorkingTimeInMs));
            Assert.That(peop.TimeLeftToSimulate, Is.Null);
        });
    }
    
    [Test]
    [TestCase(1)]
    [TestCase(10)]
    [TestCase(100)]
    [TestCase(1000)]
    [TestCase(3750)] // 16 frames per second
    [TestCase(10_000)]
    public async Task SimulatesAllNeedsOverTime(int inSteps)
    {
        const long simulationTimeInMs = 120_000;
        // one need has 2 seconds of work and 1 second of recovery
        // since two needs increase in parallel, they have 2 seconds of work, 1 + 1 second of recovery
        // so three needs have 2 seconds of work, 1 + 1 + 1 second of recovery
        // etc...
        const long expectedWorkingTimeInMs = 60_000;

        var typeId = Guid.NewGuid().ToString();
        var peop = new Peop(TypeId: typeId)
        {
            Hunger = 10,
            Fatigue = 10,
        };

        var descriptor = new PeopDescriptor(typeId, _ => peop)
        {
            Hunger = CreateEasyNeed("eating"),
            Fatigue = CreateEasyNeed("sleeping"),
        };

        long actualWorkingTimeInMs = 0;

        var construction = new TestConstruction(updateMethod: (self, _, _) =>
        {
            // The peop has already simulated its needs at this point.
            // TimeLeftToSimulate contains the remaining working time.
            actualWorkingTimeInMs += self.People.Sum(p => p.TimeLeftToSimulate ?? 0);
        });

        construction.People.Add(peop);

        var gameObjects = new List<IConstruction> { construction };
        var innerContext = new TestUpdateContext(gameObjects, new Player());
        var context = new PeopDescriptorUpdateContext(innerContext, descriptor);

        var stepTimeInMs = simulationTimeInMs / inSteps;
        Assert.That(stepTimeInMs * inSteps, Is.EqualTo(simulationTimeInMs), () => "To get the exact same result, there shouldn't be rounding errors.");

        for (var i = 0; i < inSteps; i++)
        {
            await gameObjects.UpdateAsync(context, stepTimeInMs);   
        }

        Assert.Multiple(() =>
        {
            Assert.That(peop.CurrentState, Is.EqualTo("working"));
            Assert.That(peop.Hunger, Is.EqualTo(10).Within(0.005f));
            Assert.That(peop.Fatigue, Is.EqualTo(10).Within(0.005f));
            Assert.That(actualWorkingTimeInMs, Is.EqualTo(expectedWorkingTimeInMs));
            Assert.That(peop.TimeLeftToSimulate, Is.Null);
        });
    }

    private sealed class PeopDescriptorUpdateContext(
        IUpdateContext inner,
        PeopDescriptor descriptor) : IUpdateContext
    {
        public ILogger Logger => inner.Logger;
        public IEnumerable<IConstruction> GameObjects => inner.GameObjects;
        public IPlayer Player => inner.Player;

        public PeopDescriptor GetPeopDescriptor(string id) => descriptor;
    }
}
