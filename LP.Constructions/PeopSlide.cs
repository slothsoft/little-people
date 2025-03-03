namespace LP.Constructions;

public class PeopSlide(IHasPeople Origin, IHasPeople Target, int Length) : AbstractConstruction {
    public const long TimeToExecutePerLengthInMs = 1000;

    private readonly IDictionary<IPeop, long> _progress = new Dictionary<IPeop, long>();
    
    public override Task UpdateAsync(long timePassedInMs) {
        var allPeople = Origin.People.Concat(People).ToArray();
        foreach (var peop in allPeople) {
            var progress = _progress.TryGetValue(peop, out var value) ? value : 0;
            progress += timePassedInMs;
            
            Origin.People.Remove(peop);
            People.Remove(peop);
            if (progress >= Length * TimeToExecutePerLengthInMs) {
                Target.People.Add(peop);
                _progress.Remove(peop);
            } else {
                People.Add(peop);
                _progress[peop] = progress;
            }
        }

        return Task.CompletedTask;
    }
}