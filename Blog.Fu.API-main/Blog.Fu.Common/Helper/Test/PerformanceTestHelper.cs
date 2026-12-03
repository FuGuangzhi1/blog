using System.Diagnostics;

namespace Blog.Fu.Common.Helper.Test;

public class PerformanceTestHelper
{
    public PerformanceTestHelper(Action action)
    {
        action = action ?? throw new ArgumentNullException(nameof(action));
        Stopwatch stopwatch = new();
        stopwatch.Start();
        action();
        stopwatch.Stop();
        ElapsedMilliseconds = stopwatch.ElapsedMilliseconds;
        ElapsedTicks = stopwatch.ElapsedTicks;
        Elapsed = stopwatch.Elapsed;
    }
    public long ElapsedMilliseconds { get; private set; }
    public long ElapsedTicks { get; private set; }
    public TimeSpan Elapsed { get; private set; }
}
