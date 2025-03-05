namespace LP.Constructions;

public class PeopSlide(IGameObject Origin, IGameObject Target, int Length) : AbstractConstruction, IHasOrigins, IHasTargets {
    public const long TimeToExecutePerLengthInMs = 1000;

    private readonly IDictionary<IPeop, long> _progress = new Dictionary<IPeop, long>();

    public override Task UpdateSelfAsync(IUpdateContext context, long _) {
        var allPeople = Origin.People.Concat(People).ToArray();
        foreach (var peop in allPeople) {
            if (peop.TimeLeftToSimulate == null) {
                throw new Exception($"Something went wrong - peop.TimeLeftToSimulate is null but shouldn't be!");
            }

            var progress = _progress.TryGetValue(peop, out var value) ? value : 0;
            progress += peop.TimeLeftToSimulate!.Value;

            Origin.People.Remove(peop);
            People.Remove(peop);
            if (progress >= Length * TimeToExecutePerLengthInMs) {
                peop.TimeLeftToSimulate -= Length * TimeToExecutePerLengthInMs;
                Target.People.Add(peop);
                _progress.Remove(peop);
            } else {
                People.Add(peop);
                _progress[peop] = progress;
            }
        }

        return Task.CompletedTask;
    }

    public IEnumerable<IGameObject> Origins => [Origin];
    public IEnumerable<IGameObject> Targets => [Target];
}