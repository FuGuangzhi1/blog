namespace Blog.Fu.Entities.DtoModels.Ai;

// 新增人：fgz
// 新增时间：2026-12-05 09:20
// 新增内容：AI 设置与对话 DTO。
/// <summary>
/// AI 设置保存参数
/// </summary>
public sealed class AiSettingDto
{
    public string Provider { get; set; } = "openai-compatible";
    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    /// <summary>
    /// 留空表示保留原 Key
    /// </summary>
    public string? ApiKey { get; set; }
    /// <summary>
    /// 显式清除已保存的 Key
    /// </summary>
    public bool ClearApiKey { get; set; }
    public double Temperature { get; set; } = 0.7;
    public int MaxTokens { get; set; } = 800;
    public string SystemPrompt { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
}

/// <summary>
/// 对话消息
/// </summary>
public sealed class AiChatMessageDto
{
    public string Role { get; set; } = "user";
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// 对话请求
/// </summary>
public sealed class AiChatRequestDto
{
    public List<AiChatMessageDto>? Messages { get; set; }
    /// <summary>
    /// 当前文章 ID，前台文章页可选
    /// </summary>
    public string? ArticleId { get; set; }
    /// <summary>
    /// chat / summary
    /// </summary>
    public string? Mode { get; set; }
}

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：AI 写作辅助请求：按类型生成摘要/SEO 描述/标签。
/// <summary>
/// AI 内容生成请求
/// </summary>
public sealed class AiContentRequestDto
{
    /// <summary>
    /// 生成类型：summary / seo / tags
    /// </summary>
    public string? Type { get; set; }

    public string? Title { get; set; }

    public string? Content { get; set; }
}

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：AI 模拟面试 DTO：生成面试题与评估回答。
/// <summary>
/// AI 生成面试题入参
/// </summary>
public sealed class AiInterviewGenerateRequestDto
{
    /// <summary>
    /// 目标岗位，例如：.NET 后端工程师
    /// </summary>
    public string? Role { get; set; }

    /// <summary>
    /// 技术主题，例如：Redis、并发编程
    /// </summary>
    public string? Topic { get; set; }

    /// <summary>
    /// 难度 1-5
    /// </summary>
    public int Difficulty { get; set; } = 3;
}

/// <summary>
/// AI 评估面试回答入参
/// </summary>
public sealed class AiInterviewEvaluateRequestDto
{
    public string? Role { get; set; }
    public string? Question { get; set; }
    public string? Answer { get; set; }
}
