namespace LP.Constructions;

public class GeneralSlide(IConstruction Origin, IConstruction Target, int Length, GeneralSlide.SlideType? Type = null)
    : AbstractConstruction, IHasOrigins, IHasTargets {
    public const long TimeToExecutePerLengthInMs = 1000;

    [Flags]
    public enum SlideType {
        Resource = 1,
        People = 2,
    }

    private readonly IDictionary<IResource, long> _progress = new Dictionary<IResource, long>();
    public GeneralSlide() : this(null!, null!, -1) {
    }

    public SlideType ThingsToSlide { get; set; } = Type ?? SlideType.Resource | SlideType.People;
    public IConstruction Origin { get; set; } = Origin;
    public IConstruction Target { get; set; } = Target;
    public int Length { get; set; } = Length;

    public override async Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
        var peopleLeftSlide = false;
        if ((ThingsToSlide & SlideType.People) != 0) {
            peopleLeftSlide = await UpdateSlidable(Origin.People, People, Target.People);
        }

        var resourcesLeftSlide = false;
        if ((ThingsToSlide & SlideType.Resource) != 0) {
            resourcesLeftSlide = await UpdateSlidable(Origin.Inventory, Inventory, Target.Inventory);
        }

        if (peopleLeftSlide || resourcesLeftSlide) {
            await context.UpdateGameObjectsFollowingAsync(this);
        }
    }

    private Task<bool> UpdateSlidable<TValue>(IStorage<TValue> origin, IStorage<TValue> myself, IStorage<TValue> target)
        where TValue : class, ISlidable {
        origin.MoveTo(myself);

        var everything = myself.ToArray();
        var somethingLeftSlide = false;
        foreach (var something in everything) {
            if (something.TimeLeftToSimulate == null) {
                throw new Exception($"Something went wrong - slidable.TimeLeftToSimulate is null but shouldn't be!");
            }

            if (something.CurrentProgress == null) {
                throw new Exception($"Something went wrong - slidable.CurrentProgress is null but shouldn't be!");
            }

            var progress = something.CurrentProgress!.Value;
            progress += something.TimeLeftToSimulate!.Value;

            if (progress >= Length * TimeToExecutePerLengthInMs) {
                something.TimeLeftToSimulate -= Length * TimeToExecutePerLengthInMs;
                something.CurrentProgress = null;

                myself.Remove(something);
                target.Add(something);
                somethingLeftSlide = true;
            } else {
                something.TimeLeftToSimulate = 0;
                something.CurrentProgress = progress;
            }
        }

        return Task.FromResult(somethingLeftSlide);
    }

    public IEnumerable<IConstruction> Origins =>
        [Origin];

    public IEnumerable<IConstruction> Targets =>
        [Target];

}