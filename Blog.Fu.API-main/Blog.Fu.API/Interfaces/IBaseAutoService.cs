using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.API.Interfaces;
/// <summary>
/// 
/// </summary>
/// <typeparam name="TEntity"></typeparam>
public interface IBaseAutoService<TEntity> where TEntity : BaseModel, new()
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public Task<IActionResult> AddAsync(TEntity entity);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    public Task<IActionResult> AddRangeAsync(IEnumerable<TEntity> entities);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    public Task<IActionResult> EditAsync(TEntity entity);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    public Task<IActionResult> EditRangeAsync(IEnumerable<TEntity> entities);
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult GetFieldAndDescribe();
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Task<IActionResult> QueryAllAsync();
    /// <summary>
    /// 
    /// </summary>
    /// <param name="jsonWhere"></param>
    /// <returns></returns>
    public Task<IActionResult> QueryAsync(string jsonWhere);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Task<IActionResult> RemoveAsync(Guid id);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    public Task<IActionResult> RemoveRangeAsync(IEnumerable<Guid> ids);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    public Task<IActionResult> RemoveRangeRealAsync(IEnumerable<Guid> ids);
}