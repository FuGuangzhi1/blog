using Blog.Fu.API.Services.Demo;
using Blog.Fu.Entities.DtoModels.Demo;

namespace Blog.Fu.API.Controllers;

// 新增人：fgz
// 新增时间：2026-12-08 09:55
// 新增内容：功能演示控制器。只负责 HTTP 路由、参数和权限，业务在 DemoItemService；
//           可作为后续模块“Controller 薄层 + Service 业务层 + DTO 契约”的模板。
[Controller]
[Route("api/demo/items")]
[Role("主角")]
public sealed class DemoItemController(DemoItemService service) : ControllerBase
{
    /// <summary>
    /// 获取列表
    /// </summary>
    [HttpGet]
    public Task<IActionResult> GetList(int page = 1, int size = 10, string? keyword = null)
        => service.GetListAsync(page, size, keyword);

    /// <summary>
    /// 获取
    /// </summary>
    [HttpGet("{id:guid}")]
    public Task<IActionResult> Get(Guid id) => service.GetAsync(id);

    /// <summary>
    /// 创建
    /// </summary>
    [HttpPost]
    public Task<IActionResult> Create([FromBody] DemoItemSaveDto dto) => service.CreateAsync(dto);

    /// <summary>
    /// 更新
    /// </summary>
    [HttpPut("{id:guid}")]
    public Task<IActionResult> Update(Guid id, [FromBody] DemoItemSaveDto dto)
        => service.UpdateAsync(id, dto);

    /// <summary>
    /// 删除
    /// </summary>
    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Delete(Guid id) => service.DeleteAsync(id);

    /// <summary>
    /// 上传
    /// </summary>
    [HttpPost("upload")]
    [FileSize(5)]
    [FileFormat("png,jpg,jpeg,gif,webp,pdf,txt,md,zip")]
    public Task<IActionResult> Upload(IFormFile file) => service.UploadAsync(file);
}
