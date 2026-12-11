using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.API.Controllers;

// 新增人：fgz
// 新增时间：2026-12-07 15:45
// 新增内容：BaseAutoService 的通用 CRUD 控制器基类。显式保留原有 16 个路由/动词，
//           让 10 个继承 BaseAutoService 的业务服务共用同一套薄控制器动作。
// 修改人：fgz
// 修改时间：2026-12-10 16:45
// 修改内容：通用 CRUD 会直接操作实体，统一要求管理员角色；删除无实现的 batchUpdate 路由。
[Role("主角")]
public abstract class BaseAutoApiController<TEntity>(BaseAutoService<TEntity> service) : ControllerBase
    where TEntity : BaseModel, new()
{
    /// <summary>
    /// 新增
    /// </summary>
    [HttpPost("add")]
    public virtual Task<IActionResult> AddAsync([FromBody] TEntity entity) => service.AddAsync(entity);

    /// <summary>
    /// 新增Range
    /// </summary>
    [HttpPost("addRange")]
    public virtual Task<IActionResult> AddRangeAsync([FromBody] IEnumerable<TEntity> entities) => service.AddRangeAsync(entities);

    /// <summary>
    /// 删除
    /// </summary>
    [HttpDelete("remove")]
    public virtual Task<IActionResult> RemoveAsync(Guid id) => service.RemoveAsync(id);

    /// <summary>
    /// 删除Range
    /// </summary>
    [HttpDelete("removeRange")]
    public virtual Task<IActionResult> RemoveRangeAsync([FromBody] IEnumerable<Guid> ids) => service.RemoveRangeAsync(ids);

    /// <summary>
    /// 删除Real
    /// </summary>
    [HttpDelete("removeReal")]
    public virtual Task<IActionResult> RemoveRealAsync(Guid id) => service.RemoveRealAsync(id);

    /// <summary>
    /// 删除RangeReal
    /// </summary>
    [HttpDelete("removeRangeReal")]
    public virtual Task<IActionResult> RemoveRangeRealAsync([FromBody] IEnumerable<Guid> ids) => service.RemoveRangeRealAsync(ids);

    /// <summary>
    /// 修改
    /// </summary>
    [HttpPut("edit")]
    public virtual Task<IActionResult> EditAsync([FromBody] TEntity entity) => service.EditAsync(entity);

    /// <summary>
    /// 修改Range
    /// </summary>
    [HttpPut("editRange")]
    public virtual Task<IActionResult> EditRangeAsync([FromBody] IEnumerable<TEntity> entities) => service.EditRangeAsync(entities);

    /// <summary>
    /// 查询全部
    /// </summary>
    [HttpGet("queryAll")]
    public virtual Task<IActionResult> QueryAllAsync() => service.QueryAllAsync();

    /// <summary>
    /// 查询
    /// </summary>
    [HttpGet("query")]
    public virtual Task<IActionResult> QueryAsync(string jsonWhere) => service.QueryAsync(jsonWhere);

    /// <summary>
    /// 获取FieldAndDescribe
    /// </summary>
    [HttpGet("getFieldAndDescribe")]
    public virtual IActionResult GetFieldAndDescribe() => service.GetFieldAndDescribe();

    /// <summary>
    /// 获取Excel
    /// </summary>
    [HttpGet("getExcel")]
    public virtual Task<IActionResult> GetExcel(string jsonWhere, string? sheetName = null, bool isXls = false)
        => service.GetExcel(jsonWhere, sheetName, isXls);

    /// <summary>
    /// ImportExcel
    /// </summary>
    [HttpPost("importExcel")]
    public virtual IActionResult ImportExcel(IFormFile file, bool isXlsx = false)
        => service.ImportExcel(file, isXlsx);

    /// <summary>
    /// 获取ImportExcelTemplate
    /// </summary>
    [HttpGet("getImportExcelTemplate")]
    public virtual IActionResult GetImportExcelTemplate() => service.GetImportExcelTemplate();

    /// <summary>
    /// Batch删除
    /// </summary>
    [HttpPost("batchDelete")]
    public virtual Task<IActionResult> BatchDelete(string jsonWhere) => service.BatchDelete(jsonWhere);
}
