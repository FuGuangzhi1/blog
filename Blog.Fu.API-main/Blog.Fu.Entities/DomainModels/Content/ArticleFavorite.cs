namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章收藏表，按用户维度记录。
/// <summary>
/// 文章收藏表
/// </summary>
[Table("ArticleFavorite")]
public class ArticleFavorite : ISoftDelete, IEntityCommon
{
    public Guid UserID { get; set; }
    public Guid ArticleID { get; set; }

    [JsonIgnore]
    public bool IsDeleted { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }
}
