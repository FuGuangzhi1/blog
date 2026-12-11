using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/home")]
public sealed class HomeApiController(HomeService service) : ControllerBase
{
/// <summary>
/// 查找Menu数据按ID
/// </summary>
[HttpGet("findMenuDataByID")]
public Task<IActionResult> FindMenuDataByIDAsync() => service.FindMenuDataByIDAsync();

// 修改人：fgz
// 修改时间：2026-12-08 11:40
// 修改内容：getMenu 返回完整 Resource 菜单树，属于后台内部结构，不应匿名开放；改为仅管理员可读。
/// <summary>
/// 获取Menu
/// </summary>
[Role("主角")]
[HttpGet("getMenu")]
public Task<IActionResult> GetMenu() => service.GetMenu();

/// <summary>
/// 获取全部用户角色
/// </summary>
[Role("主角")]
[HttpGet("getUserRoleAll")]
public Task<IActionResult> GetUserRoleAll() => service.GetUserRoleAll();

/// <summary>
/// 获取数据字典
/// </summary>
[HttpGet("getDataDictionary")]
public Task<IActionResult> GetDataDictionaryAsync() => service.GetDataDictionaryAsync();

}
