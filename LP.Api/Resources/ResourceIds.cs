using System.Collections.ObjectModel;

namespace LP;

public static class ResourceIds {
    // actually in use
    public const string IdLog = "log";
    public const string IdStone = "stone";
    
    private static readonly string[] AllIdsArray = [IdLog, IdStone];
    public static IReadOnlySet<string> All => new ReadOnlySet<string>(new SortedSet<string>(AllIdsArray));
    
    
    
    // not in use (yet)
    public const string IdBranch = "branch";
    public const string IdBlock = "block";
    /// <summary>This tool is used to chop wooden resources to logs.</summary>
    public const string IdHatchet = "hatchet";
    /// <summary>This tool is used to pick rock resources to logs.</summary>
    public const string IdPickaxe = "pickaxe";
}