using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/resource")]
[Role("主角")]
public sealed class ResourceApiController(ResourceService service) : BaseAutoApiController<Resource>(service)
{
[HttpGet("getResourceTree")]
public Task<IActionResult> GetResourceTreeAsync() => service.GetResourceTreeAsync();

[HttpGet("getAllResources")]
public Task<IActionResult> GetAllResourcesAsync() => service.GetAllResourcesAsync();

}