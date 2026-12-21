namespace LP;

/// <summary>
/// A game object that consumes and / or produces an <b><tt>IResource</tt></b>, possible while using the workforce
/// of one or more <b><tt>IPeop</tt></b>.
/// </summary>

public interface IConstruction : IGameObject, IHasId, IHasInventory, IHasPeople, IHasProperties {
    new string Id { get; set; }
    
    public bool ProducesPeople { get; }
    public int NeedsPeople { get; }

    public string[] ConsumesInventory { get; }
    public string[] ProducesInventory { get; }
}
