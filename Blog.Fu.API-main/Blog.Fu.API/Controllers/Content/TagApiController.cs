using Blog.Fu.API.Services;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/tag")]
public sealed class TagApiController(TagService service) : ControllerBase
{
    /// <summary>
    /// 获取公开标签列表
    /// </summary>
    [Anonymity]
    [HttpGet("getTagList")]
    public Task<IActionResult> GetTagListAsync() => service.GetTagListAsync();

    /// <summary>
    /// 获取后台标签列表
    /// </summary>
    [Role("主角")]
    [HttpGet("getAllTagList")]
    public Task<IActionResult> GetAllTagListAsync() => service.GetAllTagListAsync();

    /// <summary>
    /// 新增标签
    /// </summary>
    [Role("主角")]
    [HttpPost("addTag")]
    public Task<IActionResult> AddTagAsync([FromBody] TagSaveDto dto) => service.AddTagAsync(dto);

    /// <summary>
    /// 修改标签
    /// </summary>
    [Role("主角")]
    [HttpPut("editTag")]
    public Task<IActionResult> EditTagAsync([FromBody] TagSaveDto dto) => service.EditTagAsync(dto);

    /// <summary>
    /// 删除标签
    /// </summary>
    [Role("主角")]
    [HttpDelete("removeTag")]
    public Task<IActionResult> RemoveTagAsync(Guid id) => service.RemoveTagAsync(id);
}
