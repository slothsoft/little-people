using LP.TestHarness;

namespace LP.Constructions.Tests;

public class PeopSlideTest {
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
        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs);

        Assert.Multiple(() => {
            Assert.That(_classUnderTest.People, Is.Empty);
            Assert.That(_origin.People, Is.Empty);
            Assert.That(_target.People, Is.Empty);
        });
    }

    [Test]
    public void UpdateNothingWithOriginNoTarget() {
        var peop = new TestPeop();
        _origin.People.Add(peop);
        _classUnderTest.Update(0);

        Assert.Multiple(() => {
            Assert.That(_classUnderTest.People.CountElements(), Is.EqualTo(1));
            var slidingPeop = _classUnderTest.People.SingleOrDefault();
            Assert.That(slidingPeop, Is.Not.Null);
            Assert.That(slidingPeop!.IsSameAs(peop), Is.EqualTo(true));

            Assert.That(_origin.People, Is.Empty);
            Assert.That(_target.People, Is.Empty);
        });
    }

    [Test]
    public void UpdateHalfWithOriginNoTarget() {
        var peop = new TestPeop();
        _origin.People.Add(peop);
        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_classUnderTest.People.CountElements(), Is.EqualTo(1));

            var slidingPeop = _classUnderTest.People.SingleOrDefault();
            Assert.That(slidingPeop, Is.Not.Null);
            Assert.That(slidingPeop!.IsSameAs(peop), Is.EqualTo(true));

            Assert.That(_origin.People, Is.Empty);
            Assert.That(_target.People, Is.Empty);
        });
    }

    [Test]
    public void UpdateTwoHalfsWithOriginNoTarget() {
        var peop = new TestPeop();
        _origin.People.Add(peop);
        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);
        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_target.People.CountElements(), Is.EqualTo(1));

            var targetPeop = _target.People.SingleOrDefault();
            Assert.That(targetPeop, Is.Not.Null);
            Assert.That(targetPeop!.IsSameAs(peop), Is.EqualTo(true));

            Assert.That(_origin.People, Is.Empty);
            Assert.That(_classUnderTest.People, Is.Empty);
        });
    }

    [Test]
    public void UpdateTwoHalfsWithMultiOriginMultiTarget() {
        // first half
        var oPeop1 = new TestPeop {Inventory = new Resource(Guid.NewGuid().ToString()).InStorage<IResource>()};
        _origin.People.Add(oPeop1);

        var tPeop = new TestPeop {Inventory = new Resource(Guid.NewGuid().ToString()).InStorage<IResource>()};
        _target.People.Add(tPeop);

        Assert.Multiple(() => {
            Assert.That(_origin.People.CountElements(), Is.EqualTo(1));
            Assert.That(_classUnderTest.People, Is.Empty);
            Assert.That(_target.People.CountElements(), Is.EqualTo(1));
        });

        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_origin.People, Is.Empty);
            Assert.That(_classUnderTest.People.CountElements(), Is.EqualTo(1));
            Assert.That(_target.People.CountElements(), Is.EqualTo(1));

            var slidingPeop = _classUnderTest.People.SingleOrDefault();
            Assert.That(slidingPeop, Is.Not.Null);
            Assert.That(slidingPeop!.IsSameAs(oPeop1), Is.EqualTo(true));

            var targetPeop = _target.People.SingleOrDefault();
            Assert.That(targetPeop, Is.Not.Null);
            Assert.That(targetPeop!.IsSameAs(targetPeop), Is.EqualTo(true));
        });

        // second half
        var oPeop2 = new TestPeop {Inventory = new Resource(Guid.NewGuid().ToString()).InStorage<IResource>()};
        _origin.People.Add(oPeop2);

        _classUnderTest.Update(Length * GeneralSlide.TimeToExecutePerLengthInMs / 2);

        Assert.Multiple(() => {
            Assert.That(_origin.People, Is.Empty);
            Assert.That(_classUnderTest.People.CountElements(), Is.EqualTo(1));
            Assert.That(_target.People.CountElements(), Is.EqualTo(2));

            var slidingPeop = _classUnderTest.People.SingleOrDefault();
            Assert.That(slidingPeop, Is.Not.Null);
            Assert.That(slidingPeop!.IsSameAs(oPeop2), Is.EqualTo(true));

            var targetPeop = _target.People.SingleOrDefault(p => p.Id == tPeop.Id);
            Assert.That(targetPeop, Is.Not.Null);
            Assert.That(targetPeop!.IsSameAs(tPeop), Is.EqualTo(true));

            var originPeop = _target.People.SingleOrDefault(p => p.Id == oPeop1.Id);
            Assert.That(originPeop, Is.Not.Null);
            Assert.That(originPeop!.IsSameAs(oPeop1), Is.EqualTo(true));
        });
    }
}