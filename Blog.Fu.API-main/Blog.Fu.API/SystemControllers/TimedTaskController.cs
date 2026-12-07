global using Blog.Fu.API.Utilities.AOPFilter.Filters;

namespace Blog.Fu.API.SystemControllers;
[NonController]

/// <summary>
/// Timing task
/// </summary>
/// <remarks>
/// 
/// </remarks>
/// <param name="hostingEnvironment"></param>
[Role("主角")]
public sealed class TimedTaskController(IWebHostEnvironment hostingEnvironment) : IAutoApi
{
    private static IDisposable? deleteUselessFileIntervalDispose;

    /// <summary>
    ///  Open delete useless file task 
    /// </summary>
    public void OpenDeleteUselessFileTask()
    {
        IObservable<long> interval = Observable.Interval(TimeSpan.FromHours(2));
        deleteUselessFileIntervalDispose = deleteUselessFileIntervalDispose is null
            ? interval.Subscribe(_ =>
          {
              FileController fileController = new(hostingEnvironment);
              fileController.DeleteFile();
          })
            : throw new Exception("已开启任务");
    }
    /// <summary>
    ///  Close delete useless file task 
    /// </summary>
    public void CloseDeleteUselessFileTask()
    {
        deleteUselessFileIntervalDispose?.Dispose();
    }

}
