using System.Text.Json.Serialization;

namespace LP.Constructions;

public class PeopSlide(IConstruction Origin, IConstruction Target, int Length) : AbstractConstruction, IHasOrigins, IHasTargets {
    public const long TimeToExecutePerLengthInMs = 1000;

    public PeopSlide() : this(null!, null!, -1) {
    }

    public IConstruction Origin { get; init; } = Origin;
    public IConstruction Target { get; init; } = Target;
    public int Length { get; init; } = Length;

    public override Task UpdateSelfAsync(IUpdateContext context, long _) {
        Origin.MovePeopleTo(this);

        var allPeople = People.ToArray();
        var peopLeftSlide = false;
        foreach (var peop in allPeople) {
            if (peop.TimeLeftToSimulate == null) {
                throw new Exception($"Something went wrong - peop.TimeLeftToSimulate is null but shouldn't be!");
            }

            if (peop.CurrentProgress == null) {
                throw new Exception($"Something went wrong - peop.CurrentProgress is null but shouldn't be!");
            }

            var progress = peop.CurrentProgress!.Value;
            progress += peop.TimeLeftToSimulate!.Value;

            if (progress >= Length * TimeToExecutePerLengthInMs) {
                peop.TimeLeftToSimulate -= Length * TimeToExecutePerLengthInMs;
                peop.CurrentProgress = null;

                People.Remove(peop);
                Target.People.Add(peop);
                peopLeftSlide = true;
            } else {
                peop.TimeLeftToSimulate = 0;
                peop.CurrentProgress = progress;
            }
        }

        if (peopLeftSlide) {
            return context.UpdateGameObjectsFollowingAsync(this);
        }

        return Task.CompletedTask;
    }

    // TODO: [JsonIgnore] is really ugly at this point, because the project LP.Savegame is suppopsed to do the saving entirely
    // I am not entirely sure how to fix it, though
    [JsonIgnore] public IEnumerable<IConstruction> Origins => [Origin];
    [JsonIgnore] public IEnumerable<IConstruction> Targets => [Target];
}