using Blog.Fu.Entities.DomainModels.Ai;
using Blog.Fu.Entities.DtoModels.Ai;

using System.Text.Json;

namespace Blog.Fu.API.Services.AI;

[NonController]
// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：AI 模拟面试服务。复用后台 AI 设置生成面试题、参考答案与考察要点，并评估候选人回答。
/// <summary>
/// AI 模拟面试服务
/// </summary>
/// <param name="dbContext"></param>
/// <param name="providerClient"></param>
/// <param name="secretProtector"></param>
public sealed class AiInterviewService(
    BlogDBContext dbContext,
    AiProviderClient providerClient,
    AiSecretProtector secretProtector) : IAutoApi
{
    /// <summary>
    /// 生成一道面试题、参考答案与考察要点
    /// </summary>
    /// <param name="request">目标岗位、主题与难度</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<IActionResult> GenerateQuestionAsync(AiInterviewGenerateRequestDto request,
        CancellationToken cancellationToken = default)
    {
        (AiSetting? setting, string apiKey, string? settingError) = await ResolveSettingAsync(cancellationToken);
        if (settingError is not null || setting is null)
        {
            return Error(message: settingError ?? "AI 配置不可用", state: 400);
        }

        string role = NormalizeText(request.Role, 100) ?? "软件工程师";
        string topic = NormalizeText(request.Topic, 100) ?? "综合技术";
        int difficulty = Math.Clamp(request.Difficulty, 1, 5);
        string instruction = "你是一位资深技术面试官，请使用中文。"
            + "请严格输出 JSON，不要使用 Markdown 代码块或输出额外解释，格式："
            + "{\"question\":\"面试题\",\"referenceAnswer\":\"参考答案\",\"keyPoints\":[\"要点1\",\"要点2\",\"要点3\"]}";
        string systemPrompt = string.IsNullOrWhiteSpace(setting.SystemPrompt)
            ? instruction
            : $"{setting.SystemPrompt}\n{instruction}";
        List<AiChatMessageDto> messages =
        [
            new() { Role = "system", Content = systemPrompt },
            new()
            {
                Role = "user",
                Content = $"目标岗位：{role}\n技术主题：{topic}\n难度：{difficulty}/5\n请生成 1 道面试题，并给出参考答案与 3 个考察要点。"
            }
        ];

        (string? text, string? error) = await CollectAsync(setting, apiKey, messages, cancellationToken);
        if (error is not null)
        {
            return Error(message: error, state: 502);
        }

        InterviewQuestionResult? parsed = TryParseJson<InterviewQuestionResult>(text);
        string question = NormalizeText(parsed?.Question, 2000) ?? text!.Trim();
        string referenceAnswer = NormalizeText(parsed?.ReferenceAnswer, 4000) ?? string.Empty;
        List<string> keyPoints = (parsed?.KeyPoints ?? [])
            .Select(x => NormalizeText(x, 300))
            .Where(x => x is not null)
            .Cast<string>()
            .Take(8)
            .ToList();
        return Success(data: new { question, referenceAnswer, keyPoints });
    }

    /// <summary>
    /// 评估候选人的面试回答
    /// </summary>
    /// <param name="request">岗位、问题与回答</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<IActionResult> EvaluateAnswerAsync(AiInterviewEvaluateRequestDto request,
        CancellationToken cancellationToken = default)
    {
        string? question = NormalizeText(request.Question, 2000);
        string? answer = NormalizeText(request.Answer, 4000);
        if (question is null)
        {
            return Error(message: "面试题不能为空", state: 400);
        }
        if (answer is null)
        {
            return Error(message: "回答内容不能为空", state: 400);
        }

        (AiSetting? setting, string apiKey, string? settingError) = await ResolveSettingAsync(cancellationToken);
        if (settingError is not null || setting is null)
        {
            return Error(message: settingError ?? "AI 配置不可用", state: 400);
        }

        string role = NormalizeText(request.Role, 100) ?? "软件工程师";
        string instruction = "你是一位资深技术面试官，请使用中文评价候选人的回答。"
            + "请严格输出 JSON，不要使用 Markdown 代码块或输出额外解释，格式："
            + "{\"score\":0,\"verdict\":\"简短评价\",\"strengths\":[\"优点\"],\"improvements\":[\"改进建议\"],\"sampleAnswer\":\"参考回答\"}。"
            + "score 为 0-100 的整数；verdict 不超过 60 字；strengths/improvements 各 1-4 条。";
        string systemPrompt = string.IsNullOrWhiteSpace(setting.SystemPrompt)
            ? instruction
            : $"{setting.SystemPrompt}\n{instruction}";
        List<AiChatMessageDto> messages =
        [
            new() { Role = "system", Content = systemPrompt },
            new()
            {
                Role = "user",
                Content = $"目标岗位：{role}\n面试题：{question}\n候选人回答：{answer}"
            }
        ];

        (string? text, string? error) = await CollectAsync(setting, apiKey, messages, cancellationToken);
        if (error is not null)
        {
            return Error(message: error, state: 502);
        }

        InterviewEvaluationResult? parsed = TryParseJson<InterviewEvaluationResult>(text);
        if (parsed is null)
        {
            return Success(data: new
            {
                score = 0,
                verdict = text!.Trim(),
                strengths = Array.Empty<string>(),
                improvements = Array.Empty<string>(),
                sampleAnswer = string.Empty
            });
        }

        return Success(data: new
        {
            score = Math.Clamp(parsed.Score, 0, 100),
            verdict = NormalizeText(parsed.Verdict, 500) ?? string.Empty,
            strengths = CleanList(parsed.Strengths),
            improvements = CleanList(parsed.Improvements),
            sampleAnswer = NormalizeText(parsed.SampleAnswer, 4000) ?? string.Empty
        });
    }

    private async Task<(AiSetting? Setting, string ApiKey, string? Error)> ResolveSettingAsync(CancellationToken cancellationToken)
    {
        AiSetting? setting = await dbContext.AiSettings
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsEnabled)
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .FirstOrDefaultAsync(cancellationToken);
        if (setting is null)
        {
            return (null, string.Empty, "AI 助手尚未配置，请先在后台「系统管理 → AI 设置」中填写模型与 Key。");
        }
        if (string.IsNullOrWhiteSpace(setting.BaseUrl) || string.IsNullOrWhiteSpace(setting.Model))
        {
            return (null, string.Empty, "AI 配置不完整，请填写接口地址与模型名称。");
        }
        string apiKey = secretProtector.Unprotect(setting.ApiKeyCipher);
        if (string.IsNullOrWhiteSpace(apiKey) && !IsLocalEndpoint(setting.BaseUrl))
        {
            return (null, string.Empty, "AI Key 未配置或已失效，请在后台重新保存 Key。");
        }
        return (setting, apiKey, null);
    }

    private async Task<(string? Text, string? Error)> CollectAsync(
        AiSetting setting,
        string apiKey,
        List<AiChatMessageDto> messages,
        CancellationToken cancellationToken)
    {
        StringBuilder builder = new();
        await foreach (AiStreamEvent streamEvent in providerClient.StreamAsync(setting, apiKey, messages, cancellationToken))
        {
            if (!string.IsNullOrEmpty(streamEvent.Error))
            {
                return (null, streamEvent.Error);
            }
            if (!string.IsNullOrEmpty(streamEvent.Delta))
            {
                _ = builder.Append(streamEvent.Delta);
            }
        }
        string text = builder.ToString().Trim();
        return text.Length == 0 ? (null, "AI 未返回内容，请稍后重试") : (text, null);
    }

    private static T? TryParseJson<T>(string? text) where T : class
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }
        string value = text.Trim();
        int start = value.IndexOf('{');
        int end = value.LastIndexOf('}');
        if (start < 0 || end <= start)
        {
            return null;
        }
        try
        {
            return JsonSerializer.Deserialize<T>(value[start..(end + 1)], new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static List<string> CleanList(List<string>? values)
    {
        return (values ?? [])
            .Select(x => NormalizeText(x, 500))
            .Where(x => x is not null)
            .Cast<string>()
            .Take(6)
            .ToList();
    }

    private static bool IsLocalEndpoint(string baseUrl)
    {
        return Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? uri) && uri.IsLoopback;
    }

    private static string? NormalizeText(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        string text = value.Trim();
        return text.Length > maxLength ? text[..maxLength] : text;
    }

    private sealed class InterviewQuestionResult
    {
        public string? Question { get; set; }
        public string? ReferenceAnswer { get; set; }
        public List<string>? KeyPoints { get; set; }
    }

    private sealed class InterviewEvaluationResult
    {
        public int Score { get; set; }
        public string? Verdict { get; set; }
        public List<string>? Strengths { get; set; }
        public List<string>? Improvements { get; set; }
        public string? SampleAnswer { get; set; }
    }
}
