using Blog.Fu.Common.Helper.Excel;
using Blog.Fu.Common.Helper.Excel.Extensions;
using Blog.Fu.EFCore.Repository;
using Blog.Fu.Entities.DomainModels;

using System.Linq.Dynamic.Core;
using System.Linq.Expressions;

namespace Blog.Fu.API.Services.Infrastructure;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <remarks>
/// 
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public abstract class BaseAutoService<TEntity>(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor)
    : EFCoreRepository(dBContext), IAutoApi, IBaseAutoService<TEntity> where TEntity : BaseModel, new()
{
    private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    // 新增人：fgz
    // 新增时间：2026-12-10 16:47
    // 新增内容：通用查询/导出的硬上限，防止无分页接口被用来一次性拉取整表。
    private const int MaxBulkRows = 5000;

    /// <summary>
    /// Add data in  table
    /// 添加数据
    /// </summary>
    /// <param name="entity">T</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> AddAsync([FromBody]TEntity entity)
    {
        await base.AddAsync(entity);
        return IAutoApi.AddSuccessTip(id: entity.ID);
    }
    /// <summary>
    /// Batch add data in table
    /// 批量添加数据
    /// </summary>
    /// <param name="entities">T list</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> AddRangeAsync([FromBody]IEnumerable<TEntity> entities)
    {
        await base.AddRangeAsync(entities);
        return IAutoApi.AddSuccessTip(ids: entities.Select(e => e.ID));
    }
    /// <summary>
    /// Soft delete data in  table
    /// 软删除数据
    /// </summary>
    /// <param name="id">Primary key</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> RemoveAsync(Guid id)
    {
        await base.SoftDeleteAsync<TEntity>(id);
        return IAutoApi.DeleteSuccessTip(id: id);
    }
    /// <summary>
    /// Batch soft delete data in  table
    /// 批量软删除数据
    /// </summary>
    /// <param name="ids">Primary key lsit</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> RemoveRangeAsync([FromBody]IEnumerable<Guid> ids)
    {
        return IAutoApi.DeleteSuccessTip(ids: await base.SoftDeleteAsync<TEntity>(ids));
    }

    /// <summary>
    /// Delete data in  table
    /// 删除数据
    /// </summary>
    /// <param name="id">Primary key</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> RemoveRealAsync(Guid id)
    {
        await base.RemoveAsync<TEntity>(id);
        return IAutoApi.DeleteSuccessTip(id: id);
    }
    /// <summary>
    /// Batch delete data in  table
    /// 批量删除数据
    /// </summary>
    /// <param name="ids">Primary key list</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> RemoveRangeRealAsync([FromBody]IEnumerable<Guid> ids)
    {
        return IAutoApi.DeleteSuccessTip(ids: await base.RemoveAsync<TEntity>(ids));
    }

    /// <summary>
    /// Edit data in  table
    /// 修改数据
    /// </summary>
    /// <param name="entity">T</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> EditAsync([FromBody]TEntity entity)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 16:47
        // 修改内容：通用编辑会直接绑定实体，先按 ID 取回旧值并恢复审计/软删除字段，
        //           避免客户端通过 JSON 篡改创建人、创建时间或把正常数据标记为已删除。
        TEntity? oldEntity = await dBContext.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == entity.ID);
        if (oldEntity is not null)
        {
            entity.IsDeleted = oldEntity.IsDeleted;
            entity.CreateTime = oldEntity.CreateTime;
            entity.CreatorID = oldEntity.CreatorID;
            entity.Creator = oldEntity.Creator;
            entity.LastModifiedID = oldEntity.LastModifiedID;
            entity.LastModified = oldEntity.LastModified;
        }

        await base.EditAsync(entity);
        return IAutoApi.EditSuccessTip(id: entity.ID);
    }
    /// <summary>
    /// Batch edit data in  table
    /// 批量修改数据
    /// </summary>
    /// <param name="entities">T</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> EditRangeAsync([FromBody]IEnumerable<TEntity> entities)
    {
        return IAutoApi.EditSuccessTip(ids: await base.EditAsync(entities));
    }
    /// <summary>
    /// Query all data in table
    /// 查询全部数据
    /// </summary>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> QueryAllAsync()
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 16:47
        // 修改内容：通用全量查询增加行数上限，避免用户/日志等大表一次拉全量拖垮内存。
        List<TEntity> data = await dBContext.Set<TEntity>()
             .AsNoTracking()
             .Take(MaxBulkRows)
             .ToListAsync();
        return IAutoApi.QuerySuccessTip(data: data, count: data.Count);
    }
    /// <summary>
    /// Fuzzy query based on conditions in  table
    /// 根据条件数据 条件是JSON格式
    /// </summary>
    /// <param name="jsonWhere">Query where</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> QueryAsync(string jsonWhere)
    {
        (List<dynamic> data, int count) = await base.QueryAsync<TEntity>(jsonWhere);
        return IAutoApi.QuerySuccessTip(data: data, count: count);
    }
    /// <summary>
    /// Get field and describe
    /// 获取字段和描述
    /// </summary>
    /// <returns></returns>
    public virtual IActionResult GetFieldAndDescribe()
    {
        return IAutoApi.QuerySuccessTip(Extensions.GetEntityFieldAndDescribe<TEntity>(), 0);
    }

    /// <summary>
    /// GetExcel 获取Excel导出
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetExcel(string jsonWhere, string? sheetName = null, bool isXls = false)
    {
        (Expression<Func<TEntity, bool>> predicate, DefaultSQLWhere _) = jsonWhere.JsonToSqlWhere<TEntity>();
        List<TEntity> data = await dBContext.Set<TEntity>()
            .Where(predicate: predicate)
            .ToListAsync();
        byte[] byteData = ExcelHelper.ListToExcel(
            dataList: data,
            sheetName: sheetName, isXls: isXls).ExeclTobyte();
        // 修改人：fgz
        // 修改时间：2026-12-08 15:20
        // 修改内容：ClosedXML 只输出 xlsx，isXls 保留参数兼容但返回 xlsx。
        return FileSuccee(byteData, "xlsx", Guid.NewGuid().ToString());
    }
    /// <summary>
    /// ImportExcel 导入Excel
    /// </summary>
    /// <returns>json</returns>
    public IActionResult ImportExcel(IFormFile file, bool isXlsx = false)
    {
        Stream bytes = file.OpenReadStream();
        System.Data.DataTable? data = ExcelHelper.StreamToDataTableList(bytes, isXlsx)?.FirstOrDefault();
        return Success(data?.DataTableToJSON());
    }
    /// <summary>
    /// Get Import Excel Template Excel 获取Excel导入模板
    /// </summary>
    /// <returns></returns>
    public IActionResult GetImportExcelTemplate()
    {
        byte[] byteData = ExcelHelper.ListToExcel(
            dataList: Enumerable.Empty<TEntity>().Append(new TEntity { })).ExeclTobyte();
        return FileSuccee(byteData, "xlsx", Guid.NewGuid().ToString());
    }
    /// <summary>
    /// BatchDelete 批量删除
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> BatchDelete(string jsonWhere)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 16:49
        // 修改内容：批量删除改回软删除，避免通用条件删除直接物理清空业务表。
        List<QueryEntity> entities = jsonWhere.ToObject<List<QueryEntity>>() ?? throw new Exception("条件格式不对");
        Expression<Func<TEntity, bool>> predicate = ExpressionExtension.ExpressionSplice<TEntity>(entities);
        _ = await dBContext.Set<TEntity>()
            .Where(predicate)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.IsDeleted, true));
        return Success();
    }
}
