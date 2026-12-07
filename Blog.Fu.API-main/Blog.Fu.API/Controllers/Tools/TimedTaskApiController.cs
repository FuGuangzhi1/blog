using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/timedTask")]
[Role("主角")]
public sealed class TimedTaskApiController(TimedTaskController service) : ControllerBase
{
[HttpPost("openDeleteUselessFileTask")]
public void OpenDeleteUselessFileTask() => service.OpenDeleteUselessFileTask();

[HttpPost("closeDeleteUselessFileTask")]
public void CloseDeleteUselessFileTask() => service.CloseDeleteUselessFileTask();

}