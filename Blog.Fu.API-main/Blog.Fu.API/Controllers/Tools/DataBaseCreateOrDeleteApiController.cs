using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/dataBaseCreateOrDelete")]
public sealed class DataBaseCreateOrDeleteApiController(DataBaseCreateOrDeleteController service) : ControllerBase
{
[HttpPost("createDataBase")]
public Task<IActionResult> CreateDataBaseAsync() => service.CreateDataBaseAsync();

[HttpDelete("deleteDataBase")]
public Task<IActionResult> DeleteDataBaseAsync() => service.DeleteDataBaseAsync();

[HttpPost("initAccessControlData")]
public Task<IActionResult> InitAccessControlDataAsync() => service.InitAccessControlDataAsync();

}