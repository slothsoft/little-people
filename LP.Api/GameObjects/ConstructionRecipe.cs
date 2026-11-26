namespace LP;

public record ConstructionRecipe
{
    /// <summary>
    /// This creates a recipe for a peop
    /// </summary>
    /// <param name="inputResource"></param>
    /// <param name="inputPeop"></param>
    /// <param name="outputResource"></param>
    /// <param name="outputPeop"></param>
    /// <param name="timeForOneExecution"></param>
    /// <returns></returns>
    public static ConstructionRecipe Simple(string? inputResource = null,
        string? inputPeop = null,
        string? outputResource = null,
        string? outputPeop = null,
        long? timeForOneExecution = null)
        => new ConstructionRecipe(
            inputResources: inputResource == null ? null : new Dictionary<string, int> { { inputResource, 1 } },
            inputPeople: inputPeop == null ? null : [inputPeop],
            outputResources: outputResource == null ? null : new Dictionary<string, int> { { outputResource, 1 } },
            outputPeople: outputPeop == null ? null : [outputPeop],
            timeForOneExecution: timeForOneExecution
        );
    
    public ConstructionRecipe(IDictionary<string, int>? inputResources = null,
        string[]? inputPeople = null,
        IDictionary<string, int>? outputResources = null,
        string[]? outputPeople = null,
        long? timeForOneExecution = null) {
        InputResources = inputResources ?? new Dictionary<string, int>();
        OutputResources = outputResources ?? new Dictionary<string, int>();
        InputPeople = inputPeople ?? [];
        OutputPeople = outputPeople ?? [];
        TimeForOneExecution = timeForOneExecution ?? 1000;
    }

    public IDictionary<string, int> InputResources { get; set; } = new Dictionary<string, int>();
    public IDictionary<string, int> OutputResources { get; set; } = new Dictionary<string, int>();

    public string[] InputPeople { get; set; } = [];
    public string[] OutputPeople { get; set; } = [];

    public long TimeForOneExecution { get; set; }
}