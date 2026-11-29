using LP.TestHarness;
using LP.Ui.DevConsole;

namespace LP.Ui.Tests.DevConsole;

public class CommandManagerTest() : AbstractManagerTest<string, IConsoleCommand>(() => new CommandManager())
{
    protected override IConsoleCommand CreateDescriptor1() => new ConsoleCommand("id1", _ => new ConsoleResult());
    protected override IConsoleCommand CreateDescriptor2() => new ConsoleCommand("id2", _ => new ConsoleResult());
}