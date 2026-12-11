using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/resource")]
[Role("主角")]
public sealed class ResourceApiController(ResourceService service) : BaseAutoApiController<Resource>(service)
{
/// <summary>
/// 获取资源树
/// </summary>
[HttpGet("getResourceTree")]
public Task<IActionResult> GetResourceTreeAsync() => service.GetResourceTreeAsync();

/// <summary>
/// 获取全部资源
/// </summary>
[HttpGet("getAllResources")]
public Task<IActionResult> GetAllResourcesAsync() => service.GetAllResourcesAsync();

}
