using Blog.Fu.Entities.DomainModels.Ip;

namespace Blog.Fu.API.Services.API;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
///
/// </summary>
/// <remarks>
///
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
public class ManagementIPService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor)
    : BaseAutoService<ManagementIP>(dBContext, httpContextAccessor),
        IAutoApi
{
    private BlogDBContext DBContext { get; } = dBContext;

    /// <summary>
    /// Fuzzy query based on conditions in ManagementIP table
    /// </summary>
    /// <param name="jsonWhere">Query where</param>
    /// <param name="managementIPTypeID">ManagementIP table type ID</param>
    /// <returns>ApiResult</returns>
    public async Task<IActionResult> QueryManagementIPAsync(
        string? jsonWhere,
        Guid? managementIPTypeID
    )
    {
        (
            System.Linq.Expressions.Expression<Func<ManagementIP, bool>> predicate,
            DefaultSQLWhere sQLWhere
        ) = jsonWhere.JsonToSqlWhere<ManagementIP>();
        var data = await DBContext.ManagementIPs
            .WhereAll(predicate: predicate)
            .ToPageNotSelect(sQLWhere: sQLWhere)
            .Join(
                DBContext.DataDictionaries.WhereIf(
                    managementIPTypeID == null,
                    x => x.ID == managementIPTypeID
                ),
                x => x.ManagementIPTypeID,
                x => x.ID,
                (x, y) =>
                    new
                    {
                        x.ID,
                        x.IPAddress,
                        x.CreateTime,
                        x.UpdateTime,
                        ManagementIPType = y.Value
                    }
            )
            .ToListAsync();
        return IAutoApi.QuerySuccessTip(
            data: data,
            count: await DBContext.ManagementIPs.WhereAll(predicate: predicate).CountAsync()
        );
    }
}
