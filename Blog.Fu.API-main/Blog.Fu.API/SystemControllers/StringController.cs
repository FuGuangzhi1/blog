namespace Blog.Fu.API.SystemControllers;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// 
/// </summary>
public sealed class StringController : IAutoApi
{
    /// <summary>
    /// 
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public string AddZeroWightString(string name)
    {
        return string.Join("", name.ToArray().Select(x => x + "\u200b"));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public string? TestDL()
    {
        return Name;
    }
}
