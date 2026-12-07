using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/home")]
public sealed class HomeApiController(HomeService service) : ControllerBase
{
[HttpGet("findMenuDataByID")]
public Task<IActionResult> FindMenuDataByIDAsync() => service.FindMenuDataByIDAsync();

[Anonymity]
[HttpGet("getMenu")]
public Task<IActionResult> GetMenu() => service.GetMenu();

[Role("主角")]
[HttpGet("getUserRoleAll")]
public Task<IActionResult> GetUserRoleAll() => service.GetUserRoleAll();

[HttpGet("getDataDictionary")]
public Task<IActionResult> GetDataDictionaryAsync() => service.GetDataDictionaryAsync();

}