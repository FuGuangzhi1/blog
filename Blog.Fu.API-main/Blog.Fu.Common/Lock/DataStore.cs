namespace Blog.Fu.Common.Lock;

public class DataStore
{
    // 创建一个 ReaderWriterLockSlim 类的实例
    private static readonly ReaderWriterLockSlim _lock = new();

    private static readonly Dictionary<int, string> _data = new();

    public static string ReadData(int key)
    {
        // 使用 ReaderWriterLockSlim 类的 EnterReadLock 方法获取读锁
        _lock.EnterReadLock();
        try
        {
            return _data[key];
        }
        finally
        {
            // 使用 ReaderWriterLockSlim 类的 ExitReadLock 方法释放读锁
            _lock.ExitReadLock();
        }
    }

    public static void WriteData(int key, string value)
    {
        // 使用 ReaderWriterLockSlim 类的 EnterWriteLock 方法获取写锁
        _lock.EnterWriteLock();
        try
        {
            _data[key] = value;
        }
        finally
        {
            // 使用 ReaderWriterLockSlim 类的 ExitWriteLock 方法释放写锁
            _lock.ExitWriteLock();
        }
    }
}
