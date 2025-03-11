namespace LP.Savegame;

public record Savegame {
    public ICollection<IConstruction> GameObjects { get; set; } = new List<IConstruction>();
}