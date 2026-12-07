using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.API.Controllers;

// 新增人：fgz
// 新增时间：2026-12-07 15:45
// 新增内容：BaseAutoService 的通用 CRUD 控制器基类。显式保留原有 16 个路由/动词，
//           让 10 个继承 BaseAutoService 的业务服务共用同一套薄控制器动作。
public abstract class BaseAutoApiController<TEntity>(BaseAutoService<TEntity> service) : ControllerBase
    where TEntity : BaseModel, new()
{
    [HttpPost("add")]
    public virtual Task<IActionResult> AddAsync([FromBody] TEntity entity) => service.AddAsync(entity);

    [HttpPost("addRange")]
    public virtual Task<IActionResult> AddRangeAsync([FromBody] IEnumerable<TEntity> entities) => service.AddRangeAsync(entities);

    [HttpDelete("remove")]
    public virtual Task<IActionResult> RemoveAsync(Guid id) => service.RemoveAsync(id);

    [HttpDelete("removeRange")]
    public virtual Task<IActionResult> RemoveRangeAsync([FromBody] IEnumerable<Guid> ids) => service.RemoveRangeAsync(ids);

    [HttpDelete("removeReal")]
    public virtual Task<IActionResult> RemoveRealAsync(Guid id) => service.RemoveRealAsync(id);

    [HttpDelete("removeRangeReal")]
    public virtual Task<IActionResult> RemoveRangeRealAsync([FromBody] IEnumerable<Guid> ids) => service.RemoveRangeRealAsync(ids);

    [HttpPut("edit")]
    public virtual Task<IActionResult> EditAsync([FromBody] TEntity entity) => service.EditAsync(entity);

    [HttpPut("editRange")]
    public virtual Task<IActionResult> EditRangeAsync([FromBody] IEnumerable<TEntity> entities) => service.EditRangeAsync(entities);

    [HttpGet("queryAll")]
    public virtual Task<IActionResult> QueryAllAsync() => service.QueryAllAsync();

    [HttpGet("query")]
    public virtual Task<IActionResult> QueryAsync(string jsonWhere) => service.QueryAsync(jsonWhere);

    [HttpGet("getFieldAndDescribe")]
    public virtual IActionResult GetFieldAndDescribe() => service.GetFieldAndDescribe();

    [HttpGet("getExcel")]
    public virtual Task<IActionResult> GetExcel(string jsonWhere, string? sheetName = null, bool isXls = false)
        => service.GetExcel(jsonWhere, sheetName, isXls);

    [HttpPost("importExcel")]
    public virtual IActionResult ImportExcel(IFormFile file, bool isXlsx = false)
        => service.ImportExcel(file, isXlsx);

    [HttpGet("getImportExcelTemplate")]
    public virtual IActionResult GetImportExcelTemplate() => service.GetImportExcelTemplate();

    [HttpPost("batchDelete")]
    public virtual Task<IActionResult> BatchDelete(string jsonWhere) => service.BatchDelete(jsonWhere);

    [Obsolete("In development 开发中")]
    [HttpPost("batchUpdate")]
    public virtual IActionResult BatchUpdate(string jsonWhere) => service.BatchUpdate(jsonWhere);
}
