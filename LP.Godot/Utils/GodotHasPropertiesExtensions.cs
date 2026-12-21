using Godot;

namespace LP.GodotGame.Utils;

public static class GodotHasPropertiesExtensions
{
    extension(IHasProperties obj)
    {
        public Color? GetColorProperty(string key)
        {
            var value = obj.GetProperty(key);
            return value == null || value.IsWhiteSpace() ? null : Color.FromHtml(value);
        }
        
        public Color GetOrCreateColorProperty(string key, Func<Color> createColor)
        {
            var result = obj.GetColorProperty(key);
            if (result == null)
            {
                result = createColor();
                obj.SetProperty(key, result);
            }
            return result.Value;
        }

        public void SetProperty(string key, Color? value)
        {
            obj.SetProperty(key, value?.ToHtml());
        }
    }
}