using System.Collections.Concurrent;

namespace Blog.Fu.EFCore.Extension.DbBulk
{
    /// <summary>
    /// 缓存服务
    /// </summary>
    public class CacheService
    {
        public static void Add<T>(string key, T value, int expireSec = 0)
        {
            CacheBody<T>.GetInstance().Add(key, value, expireSec);
        }

        public static bool ContainsKey(string key)
        {
            return CacheBody<string>.GetInstance().ContainsKey(key);
        }

        public static bool ContainsKey<T>(string key)
        {
            return CacheBody<T>.GetInstance().ContainsKey(key);
        }

        public static string? Get(string key)
        {
            return CacheBody<string>.GetInstance().Get(key);
        }

        public static T? Get<T>(string key)
        {
            return CacheBody<T>.GetInstance().Get(key);
        }

        public static IEnumerable<string> GetAllKey<T>()
        {
            return CacheBody<T>.GetInstance().GetAllKey();
        }

        public static T GetOrCreate<T>(string key, Func<T> create, int expireSec = 0)
        {
            return CacheBody<T>.GetInstance().GetOrCreate(key, create, expireSec);
        }

        public static void Remove<T>(string key)
        {
            CacheBody<T>.GetInstance().Remove(key);
        }

        public static void Update<T>(string key, T value, int expireSec = 0)
        {
            CacheBody<T>.GetInstance().Update(key, value, expireSec);
        }
    }

    public class CacheBody<T>
    {
        private partial class CacheWithExpire<TValue>
        {
            public required TValue Value { get; set; }

            /// <summary>
            /// 过期时间
            /// </summary>
            public DateTime? ExpireTime { get; set; }
        }

        private readonly ConcurrentDictionary<string, CacheWithExpire<T>> CacheModel =
            new();

        private static CacheBody<T>? _instance = null;
        private static readonly object locker = new();

        private CacheBody()
        {
        }

        public static CacheBody<T> GetInstance()
        {
            if (_instance == null)
            {
                lock (locker)
                {
                    _instance ??= new CacheBody<T>();
                }
            }

            return _instance;
        }

        public bool ContainsKey(string key)
        {
            return CacheModel.ContainsKey(key);
        }

        public T? Get(string key)
        {
            if (ContainsKey(key))
            {
                CacheBody<T>.CacheWithExpire<T> cacheValue = CacheModel[key];
                if (cacheValue.ExpireTime != null && cacheValue.ExpireTime < DateTime.Now)
                {
                    //已过期，移除过期的项
                    Remove(key);
                    return default;
                }

                return cacheValue.Value;
            }

            return default;
        }

        public T? this[string key] => Get(key);

        public void Add(string key, T value, int expireSec = 0)
        {
            DateTime? expireDate = null;
            if (expireSec > 0)
            {
                expireDate = DateTime.Now.AddSeconds(expireSec);
            }

            CacheBody<T>.CacheWithExpire<T> v = new()
            {
                ExpireTime = expireDate,
                Value = value
            };
            _ = CacheModel.GetOrAdd(key, v);
        }

        public void Update(string key, T value, int expireSec = 0)
        {
            if (!ContainsKey(key))
            {
                Add(key, value);
            }
            else
            {
                CacheBody<T>.CacheWithExpire<T> currentValue = new() { Value = value };
                if (expireSec > 0)
                {
                    currentValue.ExpireTime = DateTime.Now.AddSeconds(expireSec);
                }

                _ = CacheModel.TryUpdate(key, currentValue, default!);
            }
        }

        public void RemoveAll()
        {
            foreach (string item in GetAllKey())
            {
                Remove(item);
            }
        }

        public IEnumerable<string> GetAllKey()
        {
            return CacheModel.Keys;
        }

        public void Remove(string key)
        {
            _ = CacheModel.TryRemove(key, out _);
        }

        public T GetOrCreate(string key, Func<T> createFunc, int expireSec = 0)
        {
            if (ContainsKey(key))
            {
                return Get(key)!;
            }

            T? newval = createFunc();
            Add(key, newval, expireSec);
            return newval;
        }
    }
}