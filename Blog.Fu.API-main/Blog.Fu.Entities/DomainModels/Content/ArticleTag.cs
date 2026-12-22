using Blog.Fu.Entities.DomainModels.Account;

namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章-标签关联表（联合主键）。
/// <summary>
/// 文章标签关联表
/// </summary>
[Table("ArticleTag")]
public class ArticleTag : ISoftDelete, IEntityCommon
{
    public Guid ArticleID { get; set; }
    public Guid TagID { get; set; }

    [JsonIgnore]
    public bool IsDeleted { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }

    [JsonIgnore] public Article? Article { get; set; }
    [JsonIgnore] public Tag? Tag { get; set; }
}
