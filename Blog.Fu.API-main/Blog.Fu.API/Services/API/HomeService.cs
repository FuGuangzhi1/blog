global using Blog.Fu.API.Utilities.AOPFilter.Attributes;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.ViewModels.Menu;

namespace Blog.Fu.API.Services.API;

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
        Guid? id = HttpContext.User.Claims.FirstOrDefault(x => x.Type.Equals("User"))?.Value?.ToObject<User>()?.ID;
        if (id == null)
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
        return resourcesList is { Count: 0 } ? NoIdentity() : Succee(data: GetMenuView(resourcesList, null, []));
    }

    /// <summary>
    /// Get all menu
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetMenu()
    {
        return Succee(await dBContext.Resources.ToListAsync());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetUserRoleAll()
    {
        return Succee(await dBContext.Resources.ToListAsync());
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
        return Succee(await dBContext.DataDictionaries.AsNoTracking().ToListAsync());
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