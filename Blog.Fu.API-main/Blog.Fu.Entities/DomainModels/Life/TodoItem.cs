namespace Blog.Fu.Entities.DomainModels.Life;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：生活助手待办表，按用户隔离，支持优先级、截止日期与完成状态。
/// <summary>
/// 待办事项表
/// </summary>
[Table("TodoItem")]
public class TodoItem : BaseModel
{
    /// <summary>
    /// 所属用户 ID
    /// </summary>
    public Guid UserID { get; set; }

    /// <summary>
    /// 待办标题
    /// </summary>
    [MaxLength(200)]
    public string? Title { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [MaxLength(1000)]
    public string? Note { get; set; }

    /// <summary>
    /// 优先级：0 低、1 中、2 高
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// 截止日期（仅日期部分有效）
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// 是否已完成
    /// </summary>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// 完成时间
    /// </summary>
    public DateTime? CompletedTime { get; set; }
}
