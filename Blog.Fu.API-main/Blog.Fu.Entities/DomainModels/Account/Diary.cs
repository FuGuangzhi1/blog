namespace Blog.Fu.Entities.DomainModels.Account;

/// <summary>
/// 日记
/// </summary>
[Table("Diary")]
public class Diary : BaseModel
{
    public string? Tilte { get; set; }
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

