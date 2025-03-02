namespace LP.Resources;

public partial interface IResource : IHasCount {
    public string Id { get; }
    public int Count { get; set; }
}