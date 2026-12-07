namespace LP;

public record BoardChangeEvent(BoardChangeType Type, IBoard Board, IPosition Position);

public enum BoardChangeType
{
    Other,
    ConstructionAdded,
    ConstructionRemoved,
}
