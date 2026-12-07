using System.Collections;

namespace LP.Api.Tests;

public abstract class AbstractStorageTest<TItem>
    where TItem : class, IHasCount, IHasId {

    private readonly Func<IStorage<TItem>> _storageCreator;

    private IStorage<TItem> _storage;

    protected AbstractStorageTest(Func<IStorage<TItem>> storageCreator) {
        _storageCreator = storageCreator;
    }

    [SetUp]
    public void Setup() {
        _storage = _storageCreator();
    }

    [Test]
    public void StringifyNew() {
        Assert.That(_storage.Stringify(), Is.EqualTo("[]"));
    }

    [Test]
    public void StringifyEmpty() {
        var item = CreateNew(0);
        _storage.Add(item);
        _storage.Remove(item);

        Assert.That(_storage.Stringify(), Is.EqualTo("[]"));
    }

    private TItem CreateNew(int count = 1) {
        return CreateWithId(Guid.NewGuid().ToString(), count);
    }
    
    protected abstract TItem CreateWithId(string id, int count = 1);

    [Test]
    public void StringifyWithItem() {
        var id = Guid.NewGuid().ToString();
        var item = CreateWithId(id);
        _storage.Add(item);

        var actualStringify = _storage.Stringify();
        Assert.Multiple(() => {
            Assert.That(actualStringify, Does.StartWith("["), actualStringify);
            Assert.That(actualStringify, Does.EndWith("]"), actualStringify);
            Assert.That(actualStringify, Does.Contain(id), actualStringify);
        });
    }

    [Test]
    public void GetEnumeratorTyped() {
        var item = CreateNew();
        _storage.Add(item);

        foreach (var singleItem in _storage) {
            Assert.That(singleItem, Is.SameAs(item));
        }
    }

    [Test]
    public void GetEnumerator() {
        var item = CreateNew();
        _storage.Add(item);

        foreach (var singleItem in (IEnumerable) _storage) {
            Assert.That((object?) item, Is.SameAs(singleItem));
        }
    }

    [Test]
    public void Count() {
        Assert.That(_storage.Count(), Is.EqualTo(0));

        var item1 = CreateNew();
        _storage.Add(item1);

        Assert.That(_storage.Count(), Is.EqualTo(1));

        var item2 = CreateNew();
        _storage.Add(item2);

        Assert.That(_storage.Count(), Is.EqualTo(2));
    }

    [Test]
    public void CountElements() {
        Assert.That(_storage.CountElements(), Is.EqualTo(0));

        var item1 = CreateNew(3);
        _storage.Add(item1);

        Assert.That(_storage.CountElements(), Is.EqualTo(3));

        var item2 = CreateNew(13);
        _storage.Add(item2);

        Assert.That(_storage.CountElements(), Is.EqualTo(16));
    }

    [Test]
    public void CountElementsWithPredicate() {
        var item1 = CreateWithId("XY", 3);
        _storage.Add(item1);

        Assert.That(_storage.CountElements(i => i.Id.Contains('Y')), Is.EqualTo(3));

        var item2 = CreateWithId("YZ", 5);
        _storage.Add(item2);

        Assert.That(_storage.CountElements(i => i.Id.Contains('Y')), Is.EqualTo(8));

        var item3 = CreateWithId("ZX", 7);
        _storage.Add(item3);

        Assert.That(_storage.CountElements(i => i.Id.Contains('W')), Is.EqualTo(0));
    }

    [Test]
    public void AddSeparate() {
        _storage.AddRange(CreateNew(), CreateNew());

        Assert.That(_storage.Count(), Is.EqualTo(2));

        _storage.Add(CreateNew());

        Assert.That(_storage.Count(), Is.EqualTo(3));
    }

    [Test]
    public void AddSame() {
        var item = CreateNew();
        _storage.AddRange(item, CreateWithId(item.Id));

        Assert.That(_storage.CountElements(), Is.EqualTo(2));

        _storage.Add(CreateNew());

        Assert.That(_storage.CountElements(), Is.EqualTo(3));
    }

    [Test]
    public void RemoveSeparate() {
        var item = CreateNew();
        _storage.AddRange(item, CreateNew());

        Assert.That(_storage.Count(), Is.EqualTo(2));

        _storage.Remove(item);

        Assert.That(_storage.Count(), Is.EqualTo(1));
    }

    [Test]
    public void RemoveSame() {
        var item = CreateNew(10);
        _storage.AddRange(item, CreateNew());

        Assert.That(_storage.Count(), Is.EqualTo(2));

        _storage.Remove(item);

        Assert.That(_storage.Count(), Is.EqualTo(1));
    }

    [Test]
    public void RemoveSameId() {
        var id = Guid.NewGuid().ToString();
        var item = CreateWithId(id, 10);
        _storage.AddRange(item, CreateNew());

        Assert.That(_storage.Count(), Is.EqualTo(2));

        _storage.Remove(CreateWithId(id, 7));

        Assert.Multiple(() => {
            Assert.That(_storage.Count(), Is.EqualTo(2));

            // contains because Peop have no ID on their own
            var existingItem = _storage.SingleOrDefault(s => s.Id.Contains(id));
            Assert.That(existingItem, Is.Not.Null);
            Assert.That(existingItem!.Count, Is.EqualTo(3));
        });
    }
    
    [Test]
    public void Add_FiresChangedEventWithItemId()
    {
        var item = CreateNew();
        StorageChangedEvent? actual = null;

        _storage.OnChange += (_, args) => actual = args;

        _storage.Add(item);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual!.Ids, Contains.Item(item.Id));
    }
    
    
    [Test]
    public void AddRange_NoChangedEventForNoChange()
    {
        StorageChangedEvent? actual = null;

        _storage.OnChange += (_, args) => actual = args;

        _storage.AddRange();

        Assert.That(actual, Is.Null);
    }

    [Test]
    public void Remove_FiresChangedEventWithItemId()
    {
        var item = CreateNew();
        _storage.Add(item);

        StorageChangedEvent? actual = null;
        _storage.OnChange += (_, args) => actual = args;

        _storage.Remove(item);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual!.Ids, Contains.Item(item.Id));
    }


    [Test]
    public void RemoveRange_NoChangedEventForNoChange()
    {
        var item = CreateNew();
        _storage.Add(item);

        StorageChangedEvent? actual = null;
        _storage.OnChange += (_, args) => actual = args;

        _storage.RemoveRange();

        Assert.That(actual, Is.Null);
    }
    
    [Test]
    public void AddRange_FiresChangedEventOnlyOnceWithAllIds()
    {
        var items = new[]
        {
            CreateNew(),
            CreateNew(),
            CreateNew(),
        };

        var eventCount = 0;
        StorageChangedEvent? actual = null;

        _storage.OnChange += (_, args) =>
        {
            eventCount++;
            actual = args;
        };

        _storage.AddRange(items);

        Assert.Multiple(() =>
        {
            Assert.That(eventCount, Is.EqualTo(1));
            Assert.That(actual, Is.Not.Null);
            Assert.That(actual!.Ids, Is.EquivalentTo(items.Select(i => i.Id)));
        });
    }

    [Test]
    public void RemoveRange_FiresChangedEventOnlyOnceWithAllIds()
    {
        var items = new[]
        {
            CreateNew(),
            CreateNew(),
            CreateNew(),
        };

        _storage.AddRange(items);

        var eventCount = 0;
        StorageChangedEvent? actual = null;

        _storage.OnChange += (_, args) =>
        {
            eventCount++;
            actual = args;
        };

        _storage.RemoveRange(items);

        Assert.Multiple(() =>
        {
            Assert.That(eventCount, Is.EqualTo(1));
            Assert.That(actual, Is.Not.Null);
            Assert.That(actual!.Ids, Is.EquivalentTo(items.Select(i => i.Id)));
        });
    }
}