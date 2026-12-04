namespace Blog.Fu.Entities.DomainModels.Account;

/// <summary>
/// 日记
/// </summary>
[Table("Diary")]
public class Diary : BaseModel
{
    // 修改人：fgz 修改时间：2026-12-04 23:12
    // 修改内容：属性名 Tilte 拼写错误，改为 Title；用 Column 保持数据库列名不变。
    [Column("Tilte")]
    public string? Title { get; set; }
    /// <summary>
    /// 天气
    /// </summary>
    public string? Weather { get; set; }
    /// <summary>
    /// 心情
    /// </summary>
    public string? Mood { get; set; }
    public string? Content { get; set; }
}

