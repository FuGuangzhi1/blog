global using Blog.Fu.API.Utilities.AOPFilter.Attributes;
using Blog.Fu.API.Utilities.Auth;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.ViewModels.Menu;

namespace Blog.Fu.API.Services;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <remarks>
///  Home service 
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed class HomeService(
    BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : IAutoApi, IHomeInterface
{
    private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ??
                           throw new ArgumentNullException(nameof(httpContextAccessor));

    /// <summary>
    /// Find menuData by ID
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> FindMenuDataByIDAsync()
    {
        Guid id = HttpContext.User.GetUserId();
        if (id == Guid.Empty)
        {
            return NoIdentity();
        }

        List<Guid?> roleIds = await dBContext.UserRoles
            .Where(x => x.UserId == id)
            .Select(x => x.RoleId).ToListAsync();
        List<Guid?> resourceIDs = await dBContext.RoleResources
            .Where(x => roleIds.Contains(x.RoleID))
            .Select(x => x.ResourceID).ToListAsync();
        List<Resource> resourcesList = await dBContext.Resources
            .Where(x => resourceIDs.Contains(x.ID))
            .ToListAsync();
        return resourcesList is { Count: 0 } ? NoIdentity() : Success(data: GetMenuView(resourcesList, null, []));
    }

    /// <summary>
    /// Get all menu
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetMenu()
    {
        return Success(await dBContext.Resources.ToListAsync());
    }

    // 修改人：fgz
    // 修改时间：2026-12-04 10:30
    // 修改内容：原方法名是“用户角色”却返回 Resources（复制粘贴错误），且允许匿名读取；
    //           改为返回用户-角色关系并限制为“主角”角色。
    /// <summary>
    /// 获取全部用户-角色关系（管理员）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetUserRoleAll()
    {
        var items = await (
            from userRole in dBContext.UserRoles
            join user in dBContext.Users on userRole.UserId equals user.ID
            join role in dBContext.Roles on userRole.RoleId equals role.ID
            select new
            {
                userId = user.ID,
                account = user.Account,
                name = user.Name,
                nickName = user.NickName,
                roleId = role.ID,
                roleName = role.RoleName
            }).ToListAsync();

        return Success(data: items, total: items.Count);
    }

    // 新增人：fgz
    // 新增时间：2026-12-03 21:30
    // 新增内容：字典管理接口已收紧为“主角”角色，但前端初始化（下拉框、日志类型）普通用户也要用；
    //           这里提供一个登录即可读的字典列表，避免平民账号登录后页面空白。
    /// <summary>
    /// 获取全部字典（登录用户可用）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetDataDictionaryAsync()
    {
        return Success(await dBContext.DataDictionaries.AsNoTracking().ToListAsync());
    }

    private IList<MenuView>? GetMenuView(IEnumerable<Resource> resources,
        Guid? parentId,
        IList<MenuView> menuView)
    {
        foreach (Resource? menu in resources.Where(r => r.ParentID == parentId)
                     .OrderBy(r => r.Sort))
        {
            MenuView currentMenuView = new()
            {
                MenuId = menu.ID,
                MenuName = menu.ResourceName,
                Icon = menu.Icon,
                Level = menu.Level,
                Path = menu.Path,
                ParentId = menu.ParentID,
                Sort = menu.Sort
            };
            // 修改人：fgz
            // 修改时间：2026-12-03 18:56
            // 修改内容：与 DataDictionaryService 同一处复制粘贴错误，r.ParentID != parentId 会把兄弟节点也带上，
            //           导致菜单树重复膨胀；改为只取当前菜单的子节点。
            _ = GetMenuView(
                resources.Where(r => r.ParentID == menu.ID && r.ID != menu.ID).OrderBy(r => r.Sort),
                menu.ID,
                currentMenuView.Children);
            menuView.Add(currentMenuView);
        }

        return menuView;
    }
}