namespace LP;

public interface IGameObject {

    Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs);
}