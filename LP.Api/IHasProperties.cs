namespace LP;

public interface IHasProperties
{
    string? GetProperty(string key);
    void SetProperty(string key, string? value);
}