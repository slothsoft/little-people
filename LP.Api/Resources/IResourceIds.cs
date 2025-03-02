namespace LP.Resources;

public partial interface IResource {
    public const string IdBranch = "branch";
    public const string IdLog = "log";
    public const string IdStone = "stone";
    public const string IdBlock = "block";
    
    /// <summary>This tool is used to chop wooden resources to logs.</summary>
    public const string IdHatchet = "hatchet";
    /// <summary>This tool is used to pick rock resources to logs.</summary>
    public const string IdPickaxe = "pickaxe";
}