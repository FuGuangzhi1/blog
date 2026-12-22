namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：友情链接 DTO。
/// <summary>
/// 友情链接列表项/保存入参
/// </summary>
public sealed class FriendLinkDto
{
    public Guid? ID { get; set; }
    public string? Name { get; set; }
    public string? Url { get; set; }
    public string? Description { get; set; }
    public string? AvatarUrl { get; set; }
    public int Sort { get; set; }
    public bool IsVisible { get; set; } = true;
    public DateTime? CreateTime { get; set; }
}
