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
public sealed class JSONToLinqController : IAutoApi
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult GetSQLWhere()
    {
        return IAutoApi.QuerySuccessTip(typeof(OperatorEnum)
            .GetFields()
            .Where(x => x.Name != "value__")
            .Select(x => new SelectData
            {
                Id = x.Name,
                Value = (Attribute.GetCustomAttribute(x, typeof(DescriptionAttribute), false) as DescriptionAttribute)?.Description
            }), 0);
    }
}

