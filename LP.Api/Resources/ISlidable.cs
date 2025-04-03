namespace LP;

public interface ISlidable {
    public long? TimeLeftToSimulate { get; set; }
    public long? CurrentProgress { get; set; }
}