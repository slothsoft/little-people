using LP.TestHarness;

namespace LP.Constructions.Tests;

public class ResourceSlideTest {
    private const int Length = 7;

    private TestConstruction _origin;
    private TestConstruction _target;
    private ResourceSlide _classUnderTest;

    [SetUp]
    public void SetUp() {
        _origin = new TestConstruction();
        _target = new TestConstruction();
        _classUnderTest = new ResourceSlide(_origin, _target, Length);
    }

    [Test]
    public void UpdateNoOriginNoTarget() {
        _classUnderTest.UpdateSelfAsync(Length * PeopSlide.TimeToExecutePerLengthInMs);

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
            var slidingPeop = _classUnderTest.Inventory.SingleOrDefault();
            Assert.That(slidingPeop, Is.Not.Null);
            Assert.That(slidingPeop!.IsSameAs(resource), Is.EqualTo(true));

            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_target.Inventory, Is.Empty);
        });
    }

    [Test]
    public void UpdateHalfWithOriginNoTarget() {
        var resource = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(resource);
        _classUnderTest.UpdateSelfAsync(Length * PeopSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_classUnderTest.Inventory.CountElements(), Is.EqualTo(1));

            var slidingPeop = _classUnderTest.Inventory.SingleOrDefault();
            Assert.That(slidingPeop, Is.Not.Null);
            Assert.That(slidingPeop!.IsSameAs(resource), Is.EqualTo(true));

            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_target.Inventory, Is.Empty);
        });
    }

    [Test]
    public void UpdateTwoHalfsWithOriginNoTarget() {
        var resource = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(resource);
        _classUnderTest.UpdateSelfAsync(Length * PeopSlide.TimeToExecutePerLengthInMs / 2);
        _classUnderTest.UpdateSelfAsync(Length * PeopSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_target.Inventory.CountElements(), Is.EqualTo(1));

            var targetPeop = _target.Inventory.SingleOrDefault();
            Assert.That(targetPeop, Is.Not.Null);
            Assert.That(targetPeop!.IsSameAs(resource), Is.EqualTo(true));

            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_classUnderTest.Inventory, Is.Empty);
        });
    }

    [Test]
    public void UpdateTwoHalfsWithMultiOriginMultiTarget() {
        // first half
        var oPeop1 = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(oPeop1);

        var tPeop = new Resource(Guid.NewGuid().ToString());
        _target.Inventory.Add(tPeop);

        Assert.Multiple(() => {
            Assert.That(_origin.Inventory.CountElements(), Is.EqualTo(1));
            Assert.That(_classUnderTest.Inventory, Is.Empty);
            Assert.That(_target.Inventory.CountElements(), Is.EqualTo(1));
        });

        _classUnderTest.UpdateSelfAsync(Length * PeopSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_classUnderTest.Inventory.CountElements(), Is.EqualTo(1));
            Assert.That(_target.Inventory.CountElements(), Is.EqualTo(1));

            var slidingPeop = _classUnderTest.Inventory.SingleOrDefault();
            Assert.That(slidingPeop, Is.Not.Null);
            Assert.That(slidingPeop!.IsSameAs(oPeop1), Is.EqualTo(true));

            var targetPeop = _target.Inventory.SingleOrDefault();
            Assert.That(targetPeop, Is.Not.Null);
            Assert.That(targetPeop!.IsSameAs(targetPeop), Is.EqualTo(true));
        });

        // second half
        var oPeop2 = new Resource(Guid.NewGuid().ToString());
        _origin.Inventory.Add(oPeop2);

        _classUnderTest.UpdateSelfAsync(Length * PeopSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_origin.Inventory, Is.Empty);
            Assert.That(_classUnderTest.Inventory.CountElements(), Is.EqualTo(1));
            Assert.That(_target.Inventory.CountElements(), Is.EqualTo(2));

            var slidingPeop = _classUnderTest.Inventory.SingleOrDefault();
            Assert.That(slidingPeop, Is.Not.Null);
            Assert.That(slidingPeop!.IsSameAs(oPeop2), Is.EqualTo(true));

            var targetPeop = _target.Inventory.SingleOrDefault(p => p.Id == tPeop.Id);
            Assert.That(targetPeop, Is.Not.Null);
            Assert.That(targetPeop!.IsSameAs(tPeop), Is.EqualTo(true));

            var originPeop = _target.Inventory.SingleOrDefault(p => p.Id == oPeop1.Id);
            Assert.That(originPeop, Is.Not.Null);
            Assert.That(originPeop!.IsSameAs(oPeop1), Is.EqualTo(true));
        });
    }
}