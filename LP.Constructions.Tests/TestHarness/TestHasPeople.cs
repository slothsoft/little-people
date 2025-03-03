namespace LP.Constructions.Tests;

public class TestHasPeople(Storage<IPeop>? people = null) : IHasPeople {
    public Storage<IPeop> People { get; } = people ?? [];
}