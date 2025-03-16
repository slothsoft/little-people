namespace LP;

public interface IPeop : IHasIdAndCount, IHasInventory, IHasStringify {
    public long? TimeLeftToSimulate { get; set; }
    public long? CurrentProgress { get; set; }
}