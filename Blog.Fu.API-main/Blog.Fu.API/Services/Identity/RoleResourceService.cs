using Blog.Fu.EFCore.Data.DefautDataConfig;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services.API;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

// 新增人：fgz
// 新增时间：2026-12-04 11:12
// 新增内容：角色授权服务。权限管理页需要在“角色 - 菜单/资源”之间勾选保存，
//           角色管理接口本身只是实体 CRUD，这里补上 RoleResource 关系读写。
/// <summary>
/// 角色资源授权服务
/// </summary>
/// <param name="dBContext"></param>
public sealed class RoleResourceService(BlogDBContext dBContext) : IAutoApi
{
    /// <summary>
    /// 获取角色已授权的资源 ID
    /// </summary>
    /// <param name="roleID"></param>
    /// <returns></returns>
    public async Task<IActionResult> GetRoleResourceIdsAsync(Guid roleID)
    {
        List<Guid> resourceIDs = await dBContext.RoleResources.AsNoTracking()
            .Where(x => x.RoleID == roleID && !x.IsDeleted && x.ResourceID != null)
            .Select(x => x.ResourceID!.Value)
            .ToListAsync();

        return Succee(data: resourceIDs);
    }

    /// <summary>
    /// 保存角色授权（全量替换）
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<IActionResult> SaveRoleResourcesAsync(RoleResourceSaveDto dto)
    {
        if (dto.RoleID == Guid.Empty)
        {
            return Error(message: "角色 ID 不能为空", state: 400);
        }

        bool roleExists = await dBContext.Roles
            .AnyAsync(x => x.ID == dto.RoleID && !x.IsDeleted);
        if (!roleExists)
        {
            return Error(message: "角色不存在", state: 404);
        }

        List<Guid> resourceIDs = dto.ResourceIDs
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToList();

        if (resourceIDs.Count > 0)
        {
            List<Guid?> queryIDs = resourceIDs.Select(x => (Guid?)x).ToList();
            // 修改人：fgz
            // 修改时间：2026-12-04 12:36
            // 修改原因：历史授权里可能残留已删除菜单的 ID，直接报错会让整个角色无法保存；
            //           改为只保留仍然存在的资源，其余静默丢弃。
            List<Guid> existingIDs = await dBContext.Resources
                .Where(x => queryIDs.Contains(x.ID) && !x.IsDeleted)
                .Select(x => x.ID)
                .ToListAsync();
            resourceIDs = resourceIDs.Where(existingIDs.Contains).ToList();
        }

        // 修改人：fgz
        // 修改时间：2026-12-04 11:14
        // 修改原因：HomeService 查询菜单时没有过滤 IsDeleted，软删除的授权仍会生效，
        //           因此这里必须物理删除旧关系再写入新关系。
        int removed = await dBContext.RoleResources
            .Where(x => x.RoleID == dto.RoleID)
            .ExecuteDeleteAsync();

        if (resourceIDs.Count > 0)
        {
            List<RoleResource> entities = resourceIDs.Select(resourceID =>
            {
                RoleResource entity = new()
                {
                    RoleID = dto.RoleID,
                    ResourceID = resourceID
                };
                entity.InitDomainEntity();
                return entity;
            }).ToList();
            await dBContext.RoleResources.AddRangeAsync(entities);
            _ = await dBContext.SaveChangesAsync();
        }

        return Succee(message: "权限保存成功", data: new
        {
            roleID = dto.RoleID,
            count = resourceIDs.Count,
            removed
        });
    }
}
