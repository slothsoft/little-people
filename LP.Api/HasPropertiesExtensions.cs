namespace LP;

public static class HasPropertiesExtensions
{
    extension(IHasProperties obj)
    {
        public string GetOrCreateProperty(string key, Func<string> createString)
        {
            var result = obj.GetProperty(key);
            if (result == null)
            {
                result = createString();
                obj.SetProperty(key, result);
            }
            return result;
        }
        
        public int? GetIntProperty(string key)
        {
            var value = obj.GetProperty(key);
            return value == null || value.IsWhiteSpace() ? null : int.Parse(value);
        }

        public int GetOrCreateIntProperty(string key, Func<int> createInt)
        {
            var result = obj.GetIntProperty(key);
            if (result == null)
            {
                result = createInt();
                obj.SetProperty(key, result);
            }
            return result.Value;
        }
        
        public void SetProperty(string key, int? value)
        {
            obj.SetProperty(key, value?.ToString());
        }
    }
}