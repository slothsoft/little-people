using LP.Resources;

namespace LP;

public class Peop : IPeop {

    public string Id { get; } = Guid.NewGuid().ToString(); // TODO: this has to be calculated from the inventory later
    public int Count { get; set; } = 1;
    public Storage<IResource> Inventory { get; init; } = [];
}