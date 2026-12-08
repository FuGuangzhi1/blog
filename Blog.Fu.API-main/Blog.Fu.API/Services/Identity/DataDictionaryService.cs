using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.ViewModels.DataDictionary;

namespace Blog.Fu.API.Services.API;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。
/// <summary>
/// DataDictionary service CURD
/// </summary>
/// <remarks>
/// Constructor，Inversion of control the container dependency injection need object
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
public sealed class DataDictionaryService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : BaseAutoService<DataDictionary>(dBContext    , httpContextAccessor), IDataDictionaryInterface
{
    private BlogDBContext DBContext { get; } = dBContext;
    /// <summary>
    /// Get NG-zorro tree data
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> QueryAllDataDictionaryNZTreeViewAsync()
    {
        List<DataDictionary> data = await DBContext.DataDictionaries
             .ToListAsync();
        IList<DataDictionaryNZTreeView>? dataView = GetDataDictionaryNZTreeView(data, null, []);
        return Succee(data: dataView, total: data.Count);
    }
    /// <summary>
    /// Query dataDictionary  by parentID
    /// </summary>
    /// <param name="id">key</param>
    /// <returns></returns>
    public async Task<IActionResult> QueryDataDictionaryByParentIDAsync(Guid id)
    {
        List<SelectData> data = await DBContext
            .DataDictionaries
            .Where(d => d.ParentID == id)
            .Select(d => new SelectData
            {
                Id = d.ID.ToString(),
                Value = d.Value
            }).ToListAsync();
        return IAutoApi.QuerySuccessTip(data, data.Count);
    }
    /// <summary>
    /// Query dataDictionary find ID By name
    /// </summary>
    /// <param name="name">value</param>
    /// <returns></returns>
    public async Task<IActionResult> QueryDataDictionaryFindIDByNameAsync(string name)
    {
        Guid? id = await DBContext.DataDictionaries
            .Where(d => d.Value == name)
            .Select(d => (Guid?)d.ID)
            .FirstOrDefaultAsync();
        return IAutoApi.QuerySuccessTip(new { id }, 1);
    }
    /// <summary>
    /// Query dataDictionary data By name
    /// </summary>
    /// <param name="name">value</param>
    /// <returns></returns>
    public async Task<IActionResult> QueryDataDictionaryDataByNameAsync(string name)
    {
        Guid? id = await DBContext.DataDictionaries.Where(d => d.Value == name).Select(d => (Guid?)d.ID).FirstOrDefaultAsync();
        List<DataDictionary> data = await DBContext.DataDictionaries.Where(d => d.ParentID == id).ToListAsync();
        return IAutoApi.QuerySuccessTip(data, data.Count);
    }
    /// <summary>
    /// Recursive dataDictionary to dataDictionaryNZTreeView
    /// </summary>
    /// <param name="dataDictionarys"></param>
    /// <param name="parentId"></param>
    /// <param name="dataDictionaryView"></param>
    /// <returns></returns>
    private IList<DataDictionaryNZTreeView>? GetDataDictionaryNZTreeView(IEnumerable<DataDictionary> dataDictionarys,
                                                                               Guid? parentId,
                                                                               IList<DataDictionaryNZTreeView> dataDictionaryView)
    {
        dataDictionarys.Where(d => d.ParentID == parentId)
           .OrderBy(d => d.Sort)
            .MyForEach(d =>
            {
                DataDictionaryNZTreeView currentDataDictionaryNZTreeView = new()
                {
                    Title = d.Value,
                    Key = d.ID.ToString(),
                    Sort = d.Sort,
                };
                // 修改人：fgz
                // 修改时间：2026-12-03 18:55
                // 修改内容：这里原本写的是 d.ParentID != parentId（把兄弟节点和自身都当子节点），递归会重复展开成 O(n²)，
                //           数据成环时直接栈溢出；改为取当前节点的子节点，并排除自身避免自引用死循环。
                IOrderedEnumerable<DataDictionary> childrens = dataDictionarys
                    .Where(x => x.ParentID == d.ID && x.ID != d.ID)
                    .OrderBy(x => x.Sort);
                _ = GetDataDictionaryNZTreeView(childrens, d.ID, currentDataDictionaryNZTreeView.Children);
                dataDictionaryView.Add(currentDataDictionaryNZTreeView);
            });

        return dataDictionaryView;
    }
}

