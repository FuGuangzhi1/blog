namespace Blog.Fu.Entities.DomainModels;
/// <summary>
/// 字典表
/// </summary>
[Table("DataDictionary")]
public class DataDictionary : BaseModel
{
    /// <summary>
    /// 值
    /// </summary>
    //[Unique]
    public string Value { get; set; } = null!;
    /// <summary>
    /// 父级ID
    /// </summary>
    public Guid? ParentID { get; set; }
    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; } = 0;

    [JsonIgnore] public DataDictionary? Parent { get; set; }
    [JsonIgnore] public ICollection<DataDictionary> Children { get; set; } = [];
}

