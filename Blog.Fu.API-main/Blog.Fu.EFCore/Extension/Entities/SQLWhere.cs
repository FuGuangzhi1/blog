using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.EFCore.Extension.Entities;

public class DefaultSQLWhere
{
    /// <summary>
    /// 页数
    /// </summary>
    public int PageSize { get; set; } = 10;
    /// <summary>
    /// 当前页
    /// </summary>
    public int CurrentPage { get; set; } = 1;
    /// <summary>
    /// 排序
    /// </summary>
    public string OrderByName { get; set; } = "CreateTime desc";
    /// <summary>
    /// 查询列
    /// </summary>
    public string? SelectName { get; set; } = null;
}
public class SqlWhere<T> where T : BaseModel
{
    /// <summary>
    /// 查询实体
    /// </summary>
    public IEnumerable<QueryEntity>? QueryEntities { get; set; } = null;
    public DefaultSQLWhere Where { get; set; } = null!;

}