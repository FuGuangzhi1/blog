using Blog.Fu.Common.Helper.Excel;
using Blog.Fu.Common.Helper.Excel.Extensions;
using Blog.Fu.EFCore.Repository;
using Blog.Fu.Entities.DomainModels;

using System.Linq.Dynamic.Core;
using System.Linq.Expressions;

namespace Blog.Fu.API.Services.Tool;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <remarks>
/// 
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
/// <param name="webHostEnvironment"></param>
public abstract class BaseAutoService<TEntity>(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    IWebHostEnvironment webHostEnvironment)
    : EFCoreRepository(dBContext), IAutoApi, IBaseAutoService<TEntity> where TEntity : BaseModel, new()
{
    private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ?? throw new ArgumentNullException(nameof(httpContextAccessor));
    ///
    protected string GetMeaasge(string key, string serviceName) => HttpContext.GetServiceMultilingualMessage(webHostEnvironment, serviceName, key);

    /// <summary>
    /// Add data in  table
    /// 添加数据
    /// </summary>
    /// <param name="entity">T</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> AddAsync(TEntity entity)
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
    public virtual async Task<IActionResult> AddRangeAsync(IEnumerable<TEntity> entities)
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
    public virtual async Task<IActionResult> RemoveRangeAsync(IEnumerable<Guid> ids)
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
    public virtual async Task<IActionResult> RemoveRangeRealAsync(IEnumerable<Guid> ids)
    {
        return IAutoApi.DeleteSuccessTip(ids: await base.RemoveAsync<TEntity>(ids));
    }

    /// <summary>
    /// Edit data in  table
    /// 修改数据
    /// </summary>
    /// <param name="entity">T</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> EditAsync(TEntity entity)
    {
        await base.EditAsync(entity);
        return IAutoApi.EditSucceeTip(id: entity.ID);
    }
    /// <summary>
    /// Batch edit data in  table
    /// 批量修改数据
    /// </summary>
    /// <param name="entities">T</param>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> EditRangeAsync(IEnumerable<TEntity> entities)
    {
        return IAutoApi.EditSucceeTip(ids: await base.EditAsync(entities));
    }
    /// <summary>
    /// Query all data in table
    /// 查询全部数据
    /// </summary>
    /// <returns><see cref="AJAXResult"/> </returns>
    public virtual async Task<IActionResult> QueryAllAsync()
    {
        List<TEntity> data = await dBContext.Set<TEntity>()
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
        return FileSuccee(byteData, isXls ? "xls" : "xlsx", Guid.NewGuid().ToString());
    }
    /// <summary>
    /// ImportExcel 导入Excel
    /// </summary>
    /// <returns>json</returns>
    public IActionResult ImportExcel(IFormFile file, bool isXlsx = false)
    {
        Stream bytes = file.OpenReadStream();
        System.Data.DataTable? data = ExcelHelper.StreamToDataTableList(bytes, isXlsx)?.FirstOrDefault();
        return Succee(data?.DataTableToJSON());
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
        List<QueryEntity> entities = jsonWhere.ToObject<List<QueryEntity>>() ?? throw new Exception("条件格式不对");
        Expression<Func<TEntity, bool>> predicate = ExpressionExtension.ExpressionSplice<TEntity>(entities);
        _ = await dBContext.Set<TEntity>().Where(predicate).ExecuteDeleteAsync();
        _ = await dBContext.SaveChangesAsync();
        return Succee();
    }

    /// <summary>
    ///  BatchUpdate 批量修改
    /// </summary>
    /// <returns></returns>
    [Obsolete("In development 开发中")]
    public IActionResult BatchUpdate(string jsonWhere)
    {
        //var entities = jsonWhere.ToObject<List<QueryEntity>>() ?? throw new Exception("条件格式不对");
        //Expression<Func<Entity, bool>> predicate = ExpressionExtension<Entity>.ExpressionSplice(entities);
        //await this.dBContext.Set<Entity>().Where(predicate)
        //    .ExecuteUpdateAsync(x => x.SetProperty(x => x.UpdateTime, x => x.UpdateTime + TimeSpan.FromMinutes(1)));
        //await this.dBContext.SaveChangesAsync();
        return Succee();
    }
}
