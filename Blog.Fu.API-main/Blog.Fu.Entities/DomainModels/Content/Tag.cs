namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章标签表。与 Article 多对多，补充单分类之外的多维筛选。
/// <summary>
/// 文章标签表
/// </summary>
[Table("Tag")]
public class Tag : BaseModel
{
    /// <summary>
    /// 标签名称
    /// </summary>
    [MaxLength(50)]
    public string? Name { get; set; }

    /// <summary>
    /// 标签颜色（前端展示用，可为空）
    /// </summary>
    [MaxLength(20)]
    public string? Color { get; set; }

    /// <summary>
    /// 排序值
    /// </summary>
    public int Sort { get; set; }

    #region 导航属性
    [JsonIgnore] public ICollection<ArticleTag> ArticleTags { get; set; } = [];
    #endregion
}
