namespace LP;

/// <summary>
/// Default implementation.
/// </summary>
public class HasProperties : IHasProperties
{
    private readonly IDictionary<string, string> _properties = new Dictionary<string, string>();
        
    public string? GetProperty(string key) => _properties.TryGetValue(key, out var value) ? value : null;

    public void SetProperty(string key, string? value)
    {
        if (value is null)
        {
            _properties.Remove(key);
            return;
        }

        _properties[key] = value;
    } 
}