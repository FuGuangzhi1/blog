using Blog.Fu.API.Services.Life;
using Blog.Fu.Entities.DtoModels.Life;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/life")]
public sealed class LifeApiController(LifeService service) : ControllerBase
{
    /// <summary>
    /// 获取待办列表
    /// </summary>
    [HttpGet("getTodoList")]
    public Task<IActionResult> GetTodoListAsync(string? date = null, string? status = null)
        => service.GetTodoListAsync(date, status);

    /// <summary>
    /// 新增待办
    /// </summary>
    [HttpPost("addTodo")]
    public Task<IActionResult> AddTodoAsync([FromBody] TodoSaveDto dto) => service.AddTodoAsync(dto);

    /// <summary>
    /// 编辑待办
    /// </summary>
    [HttpPut("editTodo")]
    public Task<IActionResult> EditTodoAsync([FromBody] TodoSaveDto dto) => service.EditTodoAsync(dto);

    /// <summary>
    /// 切换待办完成状态
    /// </summary>
    [HttpPost("toggleTodo")]
    public Task<IActionResult> ToggleTodoAsync(Guid id) => service.ToggleTodoAsync(id);

    /// <summary>
    /// 删除待办
    /// </summary>
    [HttpDelete("removeTodo")]
    public Task<IActionResult> RemoveTodoAsync(Guid id) => service.RemoveTodoAsync(id);

    /// <summary>
    /// 获取习惯列表
    /// </summary>
    [HttpGet("getHabitList")]
    public Task<IActionResult> GetHabitListAsync() => service.GetHabitListAsync();

    /// <summary>
    /// 新增/编辑习惯
    /// </summary>
    [HttpPost("saveHabit")]
    public Task<IActionResult> SaveHabitAsync([FromBody] HabitSaveDto dto) => service.SaveHabitAsync(dto);

    /// <summary>
    /// 删除习惯
    /// </summary>
    [HttpDelete("removeHabit")]
    public Task<IActionResult> RemoveHabitAsync(Guid id) => service.RemoveHabitAsync(id);

    /// <summary>
    /// 切换习惯打卡状态
    /// </summary>
    [HttpPost("toggleHabitCheckin")]
    public Task<IActionResult> ToggleHabitCheckinAsync(Guid habitId, string? date = null)
        => service.ToggleHabitCheckinAsync(habitId, date);
}
