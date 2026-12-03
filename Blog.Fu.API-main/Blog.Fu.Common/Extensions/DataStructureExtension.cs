namespace Blog.Fu.Common.Extensions
{
    public static partial class Extensions
    {
        public static TValue? GetValue<Tkey, TValue>(this IDictionary<Tkey, TValue> keyValuePairs, Tkey key)
        {
            return keyValuePairs.TryGetValue(key, out TValue? value) ? value : default;
        }
    }
}
