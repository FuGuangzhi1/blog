using Blog.Fu.Entities.DomainModels;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/dataDictionary")]
[Role("主角")]
public sealed class DataDictionaryApiController(DataDictionaryService service) : BaseAutoApiController<DataDictionary>(service)
{
/// <summary>
/// 查询全部数据字典NZ树视图
/// </summary>
[HttpGet("queryAllDataDictionaryNZTreeView")]
public Task<IActionResult> QueryAllDataDictionaryNZTreeViewAsync() => service.QueryAllDataDictionaryNZTreeViewAsync();

/// <summary>
/// 查询数据字典按父级ID
/// </summary>
[HttpGet("queryDataDictionaryByParentID")]
public Task<IActionResult> QueryDataDictionaryByParentIDAsync(Guid id) => service.QueryDataDictionaryByParentIDAsync(id);

/// <summary>
/// 查询数据字典查找ID按名称
/// </summary>
[HttpGet("queryDataDictionaryFindIDByName")]
public Task<IActionResult> QueryDataDictionaryFindIDByNameAsync(string name) => service.QueryDataDictionaryFindIDByNameAsync(name);

/// <summary>
/// 查询数据字典数据按名称
/// </summary>
[HttpGet("queryDataDictionaryDataByName")]
public Task<IActionResult> QueryDataDictionaryDataByNameAsync(string name) => service.QueryDataDictionaryDataByNameAsync(name);

}
