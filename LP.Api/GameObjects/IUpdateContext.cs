namespace LP;

public interface IUpdateContext {
    IPlayer Player { get; }
    IEnumerable<IConstruction> GameObjects { get; }

    PeopDescriptor GetPeopDescriptor(string id);
}