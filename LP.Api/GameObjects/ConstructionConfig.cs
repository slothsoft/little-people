namespace LP;

public record ConstructionConfig {

    public static readonly string[] EntireInventory = ["all"];

    public bool ConsumesPeople { get; set; } = true;
    public bool ProducesPeople { get; set; } = false;

    public string[] ConsumesInventory { get; set; } = [];
    public string[] ProducesInventory { get; set; } = [];
    
    public bool ShowInMenu { get; set; } = true;
}