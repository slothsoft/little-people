namespace LP.Constructions;

public class PeopSlide(IGameObject Origin, IGameObject Target, int Length) : AbstractConstruction, IHasOrigins, IHasTargets {
    public const long TimeToExecutePerLengthInMs = 1000;

    private readonly IDictionary<string, long> _progress = new Dictionary<string, long>();

    public override Task UpdateSelfAsync(IUpdateContext context, long _) {
        var allPeople = Origin.People.Concat(People).ToArray();
        var peopLeftSlide = false;
        foreach (var peop in allPeople) {
            if (peop.TimeLeftToSimulate == null) {
                throw new Exception($"Something went wrong - peop.TimeLeftToSimulate is null but shouldn't be!");
            }

            var progress = _progress.TryGetValue(peop.Id, out var value) ? value : 0;
            progress += peop.TimeLeftToSimulate!.Value;

            Origin.People.Remove(peop);
            People.Remove(peop);
            if (progress >= Length * TimeToExecutePerLengthInMs) {
                peop.TimeLeftToSimulate -= Length * TimeToExecutePerLengthInMs;
                Target.People.Add(peop);
                _progress.Remove(peop);
                peopLeftSlide = true;
            } else {
                People.Add(peop);
                _progress[peop] = progress;
            }
        }

        if (peopLeftSlide) {
            return context.UpdateGameObjectsFollowingAsync(this);
        }

        return Task.CompletedTask;
    }

    public IEnumerable<IGameObject> Origins => [Origin];
    public IEnumerable<IGameObject> Targets => [Target];
}