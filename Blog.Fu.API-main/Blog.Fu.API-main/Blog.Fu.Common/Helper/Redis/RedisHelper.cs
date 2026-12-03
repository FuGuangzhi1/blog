using StackExchange.Redis;

namespace Blog.Fu.Common.Helper.Redis;

public class RedisClient
{
    private static readonly Lazy<ConnectionMultiplexer> LazyConnection;

    static RedisClient()
    {
        LazyConnection =
            new Lazy<ConnectionMultiplexer>(() =>
            ConnectionMultiplexer.Connect("RedisConnection"));
    }

    public static ConnectionMultiplexer Connection => LazyConnection.Value;

    public static IDatabase RedisCache => Connection.GetDatabase();
}
