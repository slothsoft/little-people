namespace LP.Constructions.Tests;

public class PeopleStorageTest : AbstractStorageTest<IPeop> {

    public PeopleStorageTest() : base(() => new Storage<IPeop>()) {
    }

    protected override IPeop CreateWithId(string id, int count = 1) {
        return new Peop {
            Inventory = new Resource(id).InStorage<IResource>(),
            Count = count,
        };
    }

}