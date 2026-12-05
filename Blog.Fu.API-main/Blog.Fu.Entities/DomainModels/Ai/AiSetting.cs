namespace Blog.Fu.Entities.DomainModels.Ai;

// 新增人：fgz
// 新增时间：2026-12-05 09:20
// 新增内容：AI 助手配置。只保留一条启用配置，API Key 以密文存储，接口只返回掩码。
/// <summary>
/// AI 助手配置
/// </summary>
[Table("AiSetting")]
public sealed class AiSetting : BaseModel
{
    /// <summary>
    /// 提供方，目前支持 openai-compatible
    /// </summary>
    [MaxLength(40)]
    public string Provider { get; set; } = "openai-compatible";

    /// <summary>
    /// 兼容 OpenAI 的接口根地址，例如 https://api.openai.com/v1
    /// </summary>
    [MaxLength(500)]
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// 模型名称，例如 gpt-4o-mini / deepseek-chat / qwen-plus
    /// </summary>
    [MaxLength(120)]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// 加密后的 API Key
    /// </summary>
    [MaxLength(2000)]
    public string ApiKeyCipher { get; set; } = string.Empty;

    /// <summary>
    /// 采样温度
    /// </summary>
    public double Temperature { get; set; } = 0.7;

    /// <summary>
    /// 单次最大输出 token
    /// </summary>
    public int MaxTokens { get; set; } = 800;

    /// <summary>
    /// 系统提示词
    /// </summary>
    [MaxLength(4000)]
    public string SystemPrompt { get; set; } =
        "你是付少博客的 AI 助手。回答要简洁、准确、友好；优先使用提供的站点文章作为依据，" +
        "资料不足时明确说明，不要编造不存在的文章或数据。";

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;
}
