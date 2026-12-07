using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/string")]
public sealed class StringApiController(StringController service) : ControllerBase
{
[Anonymity]
[HttpPost("addZeroWightString")]
public string AddZeroWightString(string name) => service.AddZeroWightString(name);

[Anonymity]
[HttpPost("testDL")]
public string? TestDL() => service.TestDL();

}