using Blog.Fu.Entities.DomainModels.Ip;

namespace Blog.Fu.API.Services.API;

/// <summary>
///
/// </summary>
/// <remarks>
///
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
/// <param name="webHostEnvironment"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
[Role("主角")]
public class ManagementIPService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    IWebHostEnvironment webHostEnvironment)
    : BaseAutoService<ManagementIP>(dBContext, httpContextAccessor,
     webHostEnvironment),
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
