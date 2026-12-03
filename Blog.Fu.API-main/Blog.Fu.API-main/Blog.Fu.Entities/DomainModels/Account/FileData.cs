namespace Blog.Fu.Entities.DomainModels.Account;

/// <summary>
/// 
/// </summary>
[Table("FileData")]
public class FileData : BaseModel
{
    /// <summary>
    /// 存入文件名字
    /// </summary>
    [MaxLength(length: 30)]
    public string? FileName { get; set; }
    /// <summary>
    /// base64数据
    /// </summary>
    public string? Base64Data { get; set; }
    /// <summary>
    /// 唯一名字
    /// </summary>
    [MaxLength(length: 200)]
    public string? GuidName { get; set; }

}

