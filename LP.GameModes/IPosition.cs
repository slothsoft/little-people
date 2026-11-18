namespace LP.GameModes;

public interface IPosition<TSelf> where TSelf : IPosition<TSelf>
{
    IEnumerable<TSelf> GenerateTilePositions(TSelf size);
}