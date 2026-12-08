using Blog.Fu.EFCore.Data.DefautDataConfig;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.ViewModels.Menu;

namespace Blog.Fu.API.Services.API;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// 菜单资源服务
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
public class ResourceService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : BaseAutoService<Resource>(dBContext, httpContextAccessor), IAutoApi
{
    // 新增人：fgz
    // 新增时间：2026-12-04 10:22
    // 新增内容：补充菜单资源树接口，角色授权页可直接展示层级结构。
    /// <summary>
    /// 查询菜单资源树（管理员）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetResourceTreeAsync()
    {
        List<Resource> resources = await dBContext.Resources
            .AsNoTracking()
            .ToListAsync();
        IList<MenuView> tree = BuildTree(resources, null, []);
        return Succee(data: tree, total: resources.Count);
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 12:40
    // 新增内容：权限管理页需要的是“未删除的扁平资源列表”，基础 queryAll 会把软删除数据也返回；
    //           同时补上新增时生成主键与非空基础字段，否则 SQLite 会插入 NULL 主键。
    /// <summary>
    /// 查询未删除的菜单资源（管理员）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetAllResourcesAsync()
    {
        List<Resource> resources = await dBContext.Resources
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Level)
            .ThenBy(x => x.Sort)
            .ToListAsync();
        return Succee(data: resources, total: resources.Count);
    }

    /// <summary>
    /// 新增菜单资源（补主键与创建信息）
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public override async Task<IActionResult> AddAsync(Resource entity)
    {
        entity.InitDomainEntity();
        return await base.AddAsync(entity);
    }

    private static IList<MenuView> BuildTree(IEnumerable<Resource> resources,
        Guid? parentId,
        IList<MenuView> nodes)
    {
        foreach (Resource resource in resources
                     .Where(x => x.ParentID == parentId)
                     .OrderBy(x => x.Sort))
        {
            MenuView node = new()
            {
                MenuId = resource.ID,
                MenuName = resource.ResourceName,
                Icon = resource.Icon,
                Level = resource.Level,
                Path = resource.Path,
                ParentId = resource.ParentID,
                Sort = resource.Sort
            };
            // 排除自身，避免脏数据形成自引用时无限递归。
            _ = BuildTree(
                resources.Where(x => x.ParentID == resource.ID && x.ID != resource.ID),
                resource.ID,
                node.Children);
            nodes.Add(node);
        }

        return nodes;
    }
}
