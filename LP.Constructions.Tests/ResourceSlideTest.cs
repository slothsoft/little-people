using LP.TestHarness;

namespace LP.Constructions.Tests;

public class ResourceSlideTest {
    private const int Length = 7;

    private TestConstruction _origin;
    private TestConstruction _target;
    private GeneralSlide _classUnderTest;

    [SetUp]
    public void SetUp() {
        _origin = new TestConstruction();
        _target = new TestConstruction();
        _classUnderTest = new GeneralSlide(_origin, _target, Length);
    }

    [Test]
    public void UpdateNoOriginNoTarget() {
        _classUnderTest.UpdateSelfAsync(Length * GeneralSlide.TimeToExecutePerLengthInMs);

        Assert.Multiple(() => {
            Assert.That(_classUnderTest.Inventory, Is.Empty);
            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_target.Inventory, Is.Empty);
        });
    }

    [Test]
    public void UpdateNothingWithOriginNoTarget() {
        var resource = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(resource);
        _classUnderTest.UpdateSelfAsync(0);

        Assert.Multiple(() => {
            Assert.That(_classUnderTest.Inventory.CountElements(), Is.EqualTo(1));
            var slidingResource = _classUnderTest.Inventory.SingleOrDefault();
            Assert.That(slidingResource, Is.Not.Null);
            Assert.That(slidingResource!.IsSameAs(resource), Is.EqualTo(true));

            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_target.Inventory, Is.Empty);
        });
    }

    [Test]
    public void UpdateHalfWithOriginNoTarget() {
        var resource = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(resource);
        _classUnderTest.UpdateSelfAsync(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_classUnderTest.Inventory.CountElements(), Is.EqualTo(1));

            var slidingResource = _classUnderTest.Inventory.SingleOrDefault();
            Assert.That(slidingResource, Is.Not.Null);
            Assert.That(slidingResource!.IsSameAs(resource), Is.EqualTo(true));

            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_target.Inventory, Is.Empty);
        });
    }

    [Test]
    public void UpdateTwoHalfsWithOriginNoTarget() {
        var resource = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(resource);
        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);
        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_target.Inventory.CountElements(), Is.EqualTo(1));

            var targetResource = _target.Inventory.SingleOrDefault();
            Assert.That(targetResource, Is.Not.Null);
            Assert.That(targetResource!.IsSameAs(resource), Is.EqualTo(true));

            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_classUnderTest.Inventory, Is.Empty);
        });
    }

    [Test]
    public void UpdateTwoHalfsWithMultiOriginMultiTarget() {
        // first half
        var oResource1 = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(oResource1);

        var tResource = new Resource(Guid.NewGuid().ToString());
        _target.Inventory.Add(tResource);

        Assert.Multiple(() => {
            Assert.That(_origin.Inventory.CountElements(), Is.EqualTo(1));
            Assert.That(_classUnderTest.Inventory, Is.Empty);
            Assert.That(_target.Inventory.CountElements(), Is.EqualTo(1));
        });

        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_classUnderTest.Inventory.CountElements(), Is.EqualTo(1));
            Assert.That(_target.Inventory.CountElements(), Is.EqualTo(1));

            var slidingResource = _classUnderTest.Inventory.SingleOrDefault();
            Assert.That(slidingResource, Is.Not.Null);
            Assert.That(slidingResource!.IsSameAs(oResource1), Is.EqualTo(true));

            var targetResource = _target.Inventory.SingleOrDefault();
            Assert.That(targetResource, Is.Not.Null);
            Assert.That(targetResource!.IsSameAs(targetResource), Is.EqualTo(true));
        });

        // second half
        var oResource2 = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(oResource2);

        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_classUnderTest.Inventory.CountElements(), Is.EqualTo(1));
            Assert.That(_target.Inventory.CountElements(), Is.EqualTo(2));

            var slidingResource = _classUnderTest.Inventory.SingleOrDefault();
            Assert.That(slidingResource, Is.Not.Null);
            Assert.That(slidingResource!.IsSameAs(oResource2), Is.EqualTo(true));

            var targetResource1 = _target.Inventory.SingleOrDefault(p => p.Id == tResource.Id);
            Assert.That(targetResource1, Is.Not.Null);
            Assert.That(targetResource1!.IsSameAs(tResource), Is.EqualTo(true));
            Assert.That(targetResource1!.Count, Is.EqualTo(1));

            var targetResource2 = _target.Inventory.SingleOrDefault(p => p.Id == oResource1.Id);
            Assert.That(targetResource2, Is.Not.Null);
            Assert.That(targetResource2!.IsSameAs(oResource1), Is.EqualTo(true));
            Assert.That(targetResource2!.Count, Is.EqualTo(1));
        });
    }
}