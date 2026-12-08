global using Blog.Fu.API.Utilities.AOPFilter.Filters;

namespace Blog.Fu.API.SystemControllers;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// Timing task
/// </summary>
/// <remarks>
/// 
/// </remarks>
/// <param name="hostingEnvironment"></param>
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
