using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/dataBaseCreateOrDelete")]
// 修改人：fgz
// 修改时间：2026-12-10 16:42
// 修改内容：建库/删库/权限初始化接口补管理员角色，避免任何已登录用户触发数据库级操作。
[Role("主角")]
public sealed class DataBaseCreateOrDeleteApiController(DataBaseCreateOrDeleteController service) : ControllerBase
{
[HttpPost("createDataBase")]
public Task<IActionResult> CreateDataBaseAsync() => service.CreateDataBaseAsync();

[HttpDelete("deleteDataBase")]
public Task<IActionResult> DeleteDataBaseAsync() => service.DeleteDataBaseAsync();

[HttpPost("initAccessControlData")]
public Task<IActionResult> InitAccessControlDataAsync() => service.InitAccessControlDataAsync();

}