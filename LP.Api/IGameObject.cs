namespace LP;

public interface IGameObject {
    Task UpdateAsync(long timePassedInMs);
}