namespace LP.Savegame;

internal record JsonSavegame {
    public List<Dictionary<string, object>> GameObjects { get; set; } = [];
}