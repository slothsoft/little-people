namespace LP.Constructions.Tests;

public class TestHasPeople(IStorage<IPeop>? people = null) : IHasPeople {
    public IStorage<IPeop> People { get; } = people ?? new Storage<IPeop>();
}