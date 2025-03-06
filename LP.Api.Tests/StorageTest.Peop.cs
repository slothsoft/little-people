namespace LP.Constructions.Tests;

public class PeopleStorageTest : AbstractStorageTest<IPeop> {

    public PeopleStorageTest() : base(() => new Storage<IPeop>()) {
    }

    protected override IPeop CreateWithId(string id, int count = 1) {
        return new Peop {
            Id = id,
            Inventory = new Resource(Guid.NewGuid().ToString()).InStorage<IResource>(),
            Count = count,
        };
    }

}