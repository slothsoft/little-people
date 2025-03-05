namespace LP;

public interface IGameObject : IHasInventory, IHasPeople {

    Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs);
}