namespace LP;

public record ConstructionConfig {
    public bool ProducesPeople { get; set; }
    public bool ConsumesPeople { get; set; }

    public string[] ConsumesInventory { get; set; } = [];
    public string[] ProducesInventory { get; set; } = [];
}