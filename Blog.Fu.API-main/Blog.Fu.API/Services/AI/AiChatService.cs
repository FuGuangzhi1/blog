using System.Runtime.CompilerServices;

using Blog.Fu.Entities.DomainModels.Ai;
using Blog.Fu.Entities.DtoModels.Ai;

namespace Blog.Fu.API.Services.AI;

// 新增人：fgz
// 新增时间：2026-12-05 09:20
// 新增内容：AI 对话编排。加载配置 → 解密 Key → 构建站点/后台上下文 → 调用兼容 OpenAI 的流式接口。
/// <summary>
/// AI 对话编排服务
/// </summary>
/// <param name="dbContext"></param>
/// <param name="providerClient"></param>
/// <param name="contextBuilder"></param>
/// <param name="secretProtector"></param>
/// <param name="logger"></param>
public sealed class AiChatService(
    BlogDBContext dbContext,
    AiProviderClient providerClient,
    AiContextBuilder contextBuilder,
    AiSecretProtector secretProtector,
    ILogger<AiChatService> logger)
{
    private const int MaxHistoryMessages = 10;

    /// <summary>
    /// 流式对话
    /// </summary>
    public async IAsyncEnumerable<AiStreamEvent> StreamAsync(
        AiChatRequestDto request,
        bool admin,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Messages is null || request.Messages.Count == 0)
        {
            yield return new AiStreamEvent(null, "请输入问题");
            yield break;
        }

        AiSetting? setting = await dbContext.AiSettings
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsEnabled)
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .FirstOrDefaultAsync(cancellationToken);
        if (setting is null)
        {
            yield return new AiStreamEvent(null, "AI 助手尚未配置，请先在后台「系统管理 → AI 设置」中填写模型与 Key。");
            yield break;
        }
        if (string.IsNullOrWhiteSpace(setting.BaseUrl) || string.IsNullOrWhiteSpace(setting.Model))
        {
            yield return new AiStreamEvent(null, "AI 配置不完整，请填写接口地址与模型名称。");
            yield break;
        }

        string apiKey = secretProtector.Unprotect(setting.ApiKeyCipher);
        if (string.IsNullOrWhiteSpace(apiKey) && !IsLocalEndpoint(setting.BaseUrl))
        {
            yield return new AiStreamEvent(null, "AI Key 未配置或已失效，请在后台重新保存 Key。");
            yield break;
        }

        string context = string.Empty;
        string? contextError = null;
        try
        {
            context = await contextBuilder.BuildAsync(request, admin, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "AI 上下文构建失败");
            contextError = "构建站点上下文失败，请稍后重试。";
        }
        if (contextError is not null)
        {
            yield return new AiStreamEvent(null, contextError);
            yield break;
        }

        List<AiChatMessageDto> messages = BuildMessages(setting, request, context, admin);
        await foreach (AiStreamEvent streamEvent in providerClient.StreamAsync(
                           setting, apiKey, messages, cancellationToken))
        {
            yield return streamEvent;
        }
    }

    private static List<AiChatMessageDto> BuildMessages(
        AiSetting setting,
        AiChatRequestDto request,
        string context,
        bool admin)
    {
        StringBuilder system = new(setting.SystemPrompt);
        _ = system.AppendLine();
        _ = system.AppendLine(admin
            ? "当前场景：博客后台管理。可以基于统计数据给出运营建议，但不要泄露 API Key、数据库细节或任何系统配置。"
            : "当前场景：博客前台读者问答。优先基于站点文章回答；引用文章时请写出标题；资料不足时明确说明。");
        if (string.Equals(request.Mode, "summary", StringComparison.OrdinalIgnoreCase))
        {
            _ = system.AppendLine("请用中文输出 3-5 条要点总结，最后给一句 30 字以内的推荐语。");
        }
        _ = system.AppendLine();
        _ = system.AppendLine("【可用上下文】");
        _ = system.AppendLine(context);

        List<AiChatMessageDto> messages =
        [
            new() { Role = "system", Content = Truncate(system.ToString(), 14000) }
        ];

        foreach (AiChatMessageDto message in (request.Messages ?? [])
                     .Where(x => !string.IsNullOrWhiteSpace(x.Content))
                     .TakeLast(MaxHistoryMessages))
        {
            string content = Truncate(message.Content.Trim(), 3000);
            if (content.Length == 0)
            {
                continue;
            }
            messages.Add(new AiChatMessageDto
            {
                Role = string.Equals(message.Role, "assistant", StringComparison.OrdinalIgnoreCase)
                    ? "assistant"
                    : "user",
                Content = content
            });
        }
        return messages;
    }

    private static bool IsLocalEndpoint(string baseUrl)
    {
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? uri))
        {
            return false;
        }
        return uri.IsLoopback
               || uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
               || uri.Host.EndsWith(".local", StringComparison.OrdinalIgnoreCase);
    }

    private static string Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }
        return value.Length <= maxLength ? value : value[..maxLength] + "…";
    }
}
