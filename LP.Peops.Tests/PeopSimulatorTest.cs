using LP.TestHarness;

namespace LP.Peops.Tests;

[TestFixture]
public partial class PeopSimulatorTest
{
    private static void ProgressTime(PeopSimulator simulator, IPeop peop, long timePassedInMs)
    {
        // this is usually done in ConstructionExtension.UpdateAsync()
        peop.TimeLeftToSimulate ??= timePassedInMs;
        simulator.ProgressTime(peop, timePassedInMs);
    }
    
    private static void Update<TPeop>(PeopSimulator simulator, TPeop peop, long timePassedInMs)
        where TPeop : IPeop, IHasState
    {
        // this is usually done in ConstructionExtension.UpdateAsync()
        peop.TimeLeftToSimulate = timePassedInMs;
        simulator.Update(new TestUpdateContext(), peop, timePassedInMs);
    }
}