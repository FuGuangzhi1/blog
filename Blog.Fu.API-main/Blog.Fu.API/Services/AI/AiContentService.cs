using Blog.Fu.Entities.DomainModels.Ai;
using Blog.Fu.Entities.DtoModels.Ai;

namespace Blog.Fu.API.Services.AI;

[NonController]
// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：AI 写作辅助服务。复用已配置的模型，一键生成文章摘要、SEO 描述与标签建议。
/// <summary>
/// AI 内容生成服务
/// </summary>
/// <param name="dbContext"></param>
/// <param name="providerClient"></param>
/// <param name="secretProtector"></param>
public sealed class AiContentService(
    BlogDBContext dbContext,
    AiProviderClient providerClient,
    AiSecretProtector secretProtector) : IAutoApi
{
    /// <summary>
    /// 生成文章摘要/SEO 描述/标签
    /// </summary>
    /// <param name="request">类型（summary/seo/tags）、标题与正文</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<IActionResult> GenerateAsync(AiContentRequestDto request, CancellationToken cancellationToken = default)
    {
        string type = (request.Type ?? "summary").Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(request.Title) && string.IsNullOrWhiteSpace(request.Content))
        {
            return Error(message: "请先填写文章标题或正文", state: 400);
        }
        if (type is not ("summary" or "seo" or "tags"))
        {
            return Error(message: "不支持的生成类型", state: 400);
        }

        AiSetting? setting = await dbContext.AiSettings
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsEnabled)
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .FirstOrDefaultAsync(cancellationToken);
        if (setting is null)
        {
            return Error(message: "AI 助手尚未配置，请先在后台「系统管理 → AI 设置」中填写模型与 Key。", state: 400);
        }
        if (string.IsNullOrWhiteSpace(setting.BaseUrl) || string.IsNullOrWhiteSpace(setting.Model))
        {
            return Error(message: "AI 配置不完整，请填写接口地址与模型名称。", state: 400);
        }
        string apiKey = secretProtector.Unprotect(setting.ApiKeyCipher);
        if (string.IsNullOrWhiteSpace(apiKey) && !IsLocalEndpoint(setting.BaseUrl))
        {
            return Error(message: "AI Key 未配置或已失效，请在后台重新保存 Key。", state: 400);
        }

        string instruction = type switch
        {
            "seo" => "请为以下文章生成 60-120 字的中文 SEO 描述，只输出描述文本，不要加引号、标题或解释。",
            "tags" => "请为以下文章提取 3-6 个中文标签，用英文逗号分隔，只输出标签列表，不要加序号、引号或解释。",
            _ => "请为以下文章生成 80-150 字的中文摘要，只输出摘要文本，不要加引号、标题或解释。"
        };
        string systemPrompt = string.IsNullOrWhiteSpace(setting.SystemPrompt)
            ? instruction
            : $"{setting.SystemPrompt}\n{instruction}";
        string articleText = $"标题：{request.Title?.Trim()}\n\n正文：\n{Truncate(request.Content ?? string.Empty, 8000)}";
        List<AiChatMessageDto> messages =
        [
            new() { Role = "system", Content = systemPrompt },
            new() { Role = "user", Content = articleText }
        ];

        StringBuilder result = new();
        await foreach (AiStreamEvent streamEvent in providerClient.StreamAsync(setting, apiKey, messages, cancellationToken))
        {
            if (!string.IsNullOrEmpty(streamEvent.Error))
            {
                return Error(message: streamEvent.Error, state: 502);
            }
            if (!string.IsNullOrEmpty(streamEvent.Delta))
            {
                _ = result.Append(streamEvent.Delta);
            }
        }

        string text = result.ToString().Trim();
        if (text.Length == 0)
        {
            return Error(message: "AI 未返回内容，请稍后重试", state: 502);
        }

        if (type == "tags")
        {
            List<string> tags = text
                .Split([',', '，', '\n', '、', ';', '；'], StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().Trim('"', '\'', '#', '-', ' '))
                .Where(x => x.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(8)
                .ToList();
            return Success(data: new { result = string.Join(", ", tags), tags });
        }

        return Success(data: new { result = text, tags = Array.Empty<string>() });
    }

    private static bool IsLocalEndpoint(string baseUrl)
    {
        return Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? uri) && uri.IsLoopback;
    }

    private static string Truncate(string text, int maxLength)
    {
        return text.Length <= maxLength ? text : text[..maxLength];
    }
}
