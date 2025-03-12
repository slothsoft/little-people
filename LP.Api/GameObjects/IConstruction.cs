namespace LP;

public interface IConstruction : IGameObject, IHasId, IHasInventory, IHasPeople {
    new string Id { get; set; }
}