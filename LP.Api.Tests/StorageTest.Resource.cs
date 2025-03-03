namespace LP.Constructions.Tests;

public class ResourcesStorageTest : AbstractStorageTest<IResource> {

    public ResourcesStorageTest() : base(() => new Storage<IResource>()) {
    }

    protected override IResource CreateWithId(string id, int count = 1) {
        return new Resource(id, count);
    }
}