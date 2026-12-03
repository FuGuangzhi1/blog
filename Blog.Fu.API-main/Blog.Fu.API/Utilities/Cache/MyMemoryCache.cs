

namespace Blog.Fu.API.Utilities.Cache;

internal class MyMemoryCache(IMemoryCache memoryCache)
{
    public T? Get<T>(string key)
    {
        return memoryCache.Get<T>(key);
    }

    public T? Set<T>(string key, T data, TimeSpan timeSpan)
    {
        return memoryCache.Set(key, data, timeSpan);
    }
    //public double Clear<T>(double percent) => this.MemoryCache.ConvertTo(percent);
}
