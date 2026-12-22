namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：友情链接表，支持后台维护与前台展示。
/// <summary>
/// 友情链接表
/// </summary>
[Table("FriendLink")]
public class FriendLink : BaseModel
{
    /// <summary>
    /// 站点名称
    /// </summary>
    [MaxLength(100)]
    public string? Name { get; set; }

    /// <summary>
    /// 站点地址
    /// </summary>
    [MaxLength(500)]
    public string? Url { get; set; }

    /// <summary>
    /// 站点简介
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// 头像/图标地址
    /// </summary>
    [MaxLength(500)]
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// 排序值（越小越靠前）
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 是否在前台展示
    /// </summary>
    public bool IsVisible { get; set; } = true;
}
