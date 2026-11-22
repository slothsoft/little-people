namespace LP;

public record ConstructionConfig {

    public static readonly string[] EntireInventory = ["all"];

    public bool ShowInMenu { get; set; } = true;
}