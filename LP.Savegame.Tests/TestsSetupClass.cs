namespace LP.Savegame.Tests;

[SetUpFixture]
public class TestsSetupClass {
    [OneTimeSetUp]
    public void GlobalSetup() {
        SavegameManager.WriteIndented = true;
    }

    [OneTimeTearDown]
    public void GlobalTeardown() {
        SavegameManager.WriteIndented = false;
    }
}