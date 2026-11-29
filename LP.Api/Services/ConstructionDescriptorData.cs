namespace LP;

public record ConstructionDescriptorData {
    public bool ShowInMenu { get; set; } = true;
    public ConstructionGroup Group { get; set; } = ConstructionGroup.Material;
}