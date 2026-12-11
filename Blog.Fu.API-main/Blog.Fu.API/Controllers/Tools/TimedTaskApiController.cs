using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/timedTask")]
[Role("主角")]
public sealed class TimedTaskApiController(TimedTaskController service) : ControllerBase
{
/// <summary>
/// Open删除Useless文件Task
/// </summary>
[HttpPost("openDeleteUselessFileTask")]
public void OpenDeleteUselessFileTask() => service.OpenDeleteUselessFileTask();

/// <summary>
/// Close删除Useless文件Task
/// </summary>
[HttpPost("closeDeleteUselessFileTask")]
public void CloseDeleteUselessFileTask() => service.CloseDeleteUselessFileTask();

}
