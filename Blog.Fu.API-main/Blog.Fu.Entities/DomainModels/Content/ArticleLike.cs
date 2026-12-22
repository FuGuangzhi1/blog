namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章点赞表，按用户维度记录，一人对一篇文章只能点赞一次。
/// <summary>
/// 文章点赞表
/// </summary>
[Table("ArticleLike")]
public class ArticleLike : ISoftDelete, IEntityCommon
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
