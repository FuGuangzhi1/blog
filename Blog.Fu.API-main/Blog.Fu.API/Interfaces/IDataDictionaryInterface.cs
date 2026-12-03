using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.API.Interfaces;
/// <summary>
///  DataDictionary abstract CURD
/// </summary>
public interface IDataDictionaryInterface : IBaseAutoService<DataDictionary>
{
    /// <summary>
    /// Get NG-zorro tree data
    /// </summary>
    /// <returns></returns>
    public Task<IActionResult> QueryAllDataDictionaryNZTreeViewAsync();
    /// <summary>
    /// Query dataDictionary  by parentID
    /// </summary>
    /// <param name="id">key</param>
    /// <returns></returns>
    public Task<IActionResult> QueryDataDictionaryByParentIDAsync(Guid id);
    /// <summary>
    /// Query dataDictionary find ID By name
    /// </summary>
    /// <param name="name">value</param>
    /// <returns></returns>
    public Task<IActionResult> QueryDataDictionaryFindIDByNameAsync(string name);
}

