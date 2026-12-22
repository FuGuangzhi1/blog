namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：前台访问埋点入参。
/// <summary>
/// 访问埋点入参
/// </summary>
public sealed class VisitTrackDto
{
    /// <summary>
    /// 访问路径（如 /blog 或 /blog/{id}）
    /// </summary>
    public string? Path { get; set; }

    /// <summary>
    /// 来源地址（document.referrer）
    /// </summary>
    public string? Referrer { get; set; }
}
