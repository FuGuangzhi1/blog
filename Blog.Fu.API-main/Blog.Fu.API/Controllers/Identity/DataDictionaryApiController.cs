using Blog.Fu.Entities.DomainModels;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/dataDictionary")]
[Role("主角")]
public sealed class DataDictionaryApiController(DataDictionaryService service) : BaseAutoApiController<DataDictionary>(service)
{
[HttpGet("queryAllDataDictionaryNZTreeView")]
public Task<IActionResult> QueryAllDataDictionaryNZTreeViewAsync() => service.QueryAllDataDictionaryNZTreeViewAsync();

[HttpGet("queryDataDictionaryByParentID")]
public Task<IActionResult> QueryDataDictionaryByParentIDAsync(Guid id) => service.QueryDataDictionaryByParentIDAsync(id);

[HttpGet("queryDataDictionaryFindIDByName")]
public Task<IActionResult> QueryDataDictionaryFindIDByNameAsync(string name) => service.QueryDataDictionaryFindIDByNameAsync(name);

[HttpGet("queryDataDictionaryDataByName")]
public Task<IActionResult> QueryDataDictionaryDataByNameAsync(string name) => service.QueryDataDictionaryDataByNameAsync(name);

}