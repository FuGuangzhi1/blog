using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

using Blog.Fu.Common.Helper.Net;
using Blog.Fu.Entities.DomainModels.Ai;
using Blog.Fu.Entities.DtoModels.Ai;

namespace Blog.Fu.API.Services.AI;

// 新增人：fgz
// 新增时间：2026-12-05 09:20
// 新增内容：OpenAI 兼容的流式客户端。支持 OpenAI / DeepSeek / Qwen / Ollama 等
//           使用 /chat/completions 协议的模型服务。
/// <summary>
/// OpenAI 兼容模型客户端
/// </summary>
/// <param name="httpClientFactory"></param>
/// <param name="logger"></param>
/// <param name="environment"></param>
public sealed class AiProviderClient(
    IHttpClientFactory httpClientFactory,
    ILogger<AiProviderClient> logger,
    IWebHostEnvironment environment)
{
    /// <summary>
    /// 流式对话，逐段返回增量内容
    /// </summary>
    public async IAsyncEnumerable<AiStreamEvent> StreamAsync(
        AiSetting setting,
        string apiKey,
        IReadOnlyList<AiChatMessageDto> messages,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:19
        // 修改内容：保存设置时校验过 URL，但 DNS 可能在之后变化；发起请求前按当前配置重新校验，
        //           防止域名解析被切换到内网地址（SSRF/DNS rebinding）。
        if (!IsBaseUrlAllowed(setting.BaseUrl, environment, out string urlReason))
        {
            yield return new AiStreamEvent(null, $"AI 接口地址不安全：{urlReason}");
            yield break;
        }

        using HttpClient client = httpClientFactory.CreateClient("ai");
        using HttpRequestMessage request = BuildRequest(setting, apiKey, messages, stream: true);
        HttpResponseMessage? response = null;
        string? connectError = null;
        try
        {
            response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or UriFormatException)
        {
            logger.LogWarning(ex, "AI 服务连接失败");
            connectError = "连接 AI 服务失败：" + ex.Message;
        }
        if (response is null)
        {
            yield return new AiStreamEvent(null, connectError ?? "连接 AI 服务失败");
            yield break;
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                string body = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogWarning("AI 服务返回 {Status}: {Body}", (int)response.StatusCode, Truncate(body, 500));
                yield return new AiStreamEvent(null,
                    $"AI 服务返回 {(int)response.StatusCode}：{ExtractProviderError(body)}");
                yield break;
            }

            string? mediaType = response.Content.Headers.ContentType?.MediaType;
            if (mediaType is null || !mediaType.Contains("event-stream", StringComparison.OrdinalIgnoreCase))
            {
                // 部分兼容服务忽略 stream=true，直接返回完整 JSON。
                string body = await response.Content.ReadAsStringAsync(cancellationToken);
                string? content = ParseNonStreamContent(body);
                if (string.IsNullOrWhiteSpace(content))
                {
                    yield return new AiStreamEvent(null, "AI 服务返回了无法解析的内容");
                }
                else
                {
                    yield return new AiStreamEvent(content, null);
                }
                yield break;
            }

            await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using StreamReader reader = new(stream);
            while (!cancellationToken.IsCancellationRequested)
            {
                string? line;
                try
                {
                    line = await reader.ReadLineAsync(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    yield break;
                }
                if (line is null)
                {
                    yield break;
                }
                if (!line.StartsWith("data:", StringComparison.Ordinal))
                {
                    continue;
                }

                string data = line[5..].Trim();
                if (data.Length == 0)
                {
                    continue;
                }
                if (data == "[DONE]")
                {
                    yield break;
                }
                if (!TryParseStreamData(data, out string? delta, out string? error))
                {
                    continue;
                }
                if (!string.IsNullOrEmpty(error))
                {
                    yield return new AiStreamEvent(null, error);
                    yield break;
                }
                if (!string.IsNullOrEmpty(delta))
                {
                    yield return new AiStreamEvent(delta, null);
                }
            }
        }
    }

    /// <summary>
    /// 连接测试（非流式）
    /// </summary>
    public async Task<(bool Ok, string Message, int LatencyMs)> TestAsync(
        AiSetting setting,
        string apiKey,
        CancellationToken cancellationToken)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        try
        {
            using HttpClient client = httpClientFactory.CreateClient("ai");
            List<AiChatMessageDto> messages =
            [
                new() { Role = "system", Content = "You are a connectivity test. Reply with OK only." },
                new() { Role = "user", Content = "ping" }
            ];
            using HttpRequestMessage request = BuildRequest(setting, apiKey, messages, stream: false);
            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            stopwatch.Stop();
            if (!response.IsSuccessStatusCode)
            {
                return (false, $"HTTP {(int)response.StatusCode}：{ExtractProviderError(body)}", (int)stopwatch.ElapsedMilliseconds);
            }

            string? content = ParseNonStreamContent(body);
            return string.IsNullOrWhiteSpace(content)
                ? (false, "接口返回格式无法解析", (int)stopwatch.ElapsedMilliseconds)
                : (true, Truncate(content.Trim(), 120), (int)stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or UriFormatException)
        {
            stopwatch.Stop();
            return (false, "连接失败：" + ex.Message, (int)stopwatch.ElapsedMilliseconds);
        }
    }

    private static HttpRequestMessage BuildRequest(
        AiSetting setting,
        string apiKey,
        IReadOnlyList<AiChatMessageDto> messages,
        bool stream)
    {
        string endpoint = BuildEndpoint(setting.BaseUrl);
        var payload = new
        {
            model = setting.Model,
            messages = messages.Select(x => new
            {
                role = NormalizeRole(x.Role),
                content = x.Content
            }),
            temperature = Math.Clamp(setting.Temperature, 0, 2),
            max_tokens = Math.Clamp(setting.MaxTokens, 16, 8192),
            stream
        };

        HttpRequestMessage request = new(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());
        }
        request.Headers.Accept.ParseAdd(stream ? "text/event-stream" : "application/json");
        return request;
    }

    private static string BuildEndpoint(string baseUrl)
    {
        string trimmed = (baseUrl ?? string.Empty).Trim().TrimEnd('/');
        if (trimmed.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }
        return trimmed + "/chat/completions";
    }

    private static string NormalizeRole(string? role)
    {
        return role switch
        {
            "assistant" => "assistant",
            "system" => "system",
            _ => "user"
        };
    }

    private static bool TryParseStreamData(string data, out string? delta, out string? error)
    {
        delta = null;
        error = null;
        try
        {
            using JsonDocument document = JsonDocument.Parse(data);
            JsonElement root = document.RootElement;
            if (root.TryGetProperty("error", out JsonElement errorElement))
            {
                error = ExtractErrorMessage(errorElement);
                return true;
            }
            if (!root.TryGetProperty("choices", out JsonElement choices)
                || choices.ValueKind != JsonValueKind.Array
                || choices.GetArrayLength() == 0)
            {
                return true;
            }

            JsonElement choice = choices[0];
            if (choice.TryGetProperty("delta", out JsonElement deltaElement)
                && deltaElement.TryGetProperty("content", out JsonElement content)
                && content.ValueKind == JsonValueKind.String)
            {
                delta = content.GetString();
            }
            else if (choice.TryGetProperty("message", out JsonElement messageElement)
                     && messageElement.TryGetProperty("content", out JsonElement messageContent)
                     && messageContent.ValueKind == JsonValueKind.String)
            {
                delta = messageContent.GetString();
            }
            else if (choice.TryGetProperty("text", out JsonElement textElement)
                     && textElement.ValueKind == JsonValueKind.String)
            {
                delta = textElement.GetString();
            }
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static string? ParseNonStreamContent(string body)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(body);
            JsonElement root = document.RootElement;
            if (root.TryGetProperty("choices", out JsonElement choices)
                && choices.ValueKind == JsonValueKind.Array
                && choices.GetArrayLength() > 0)
            {
                JsonElement choice = choices[0];
                if (choice.TryGetProperty("message", out JsonElement message)
                    && message.TryGetProperty("content", out JsonElement content)
                    && content.ValueKind == JsonValueKind.String)
                {
                    return content.GetString();
                }
                if (choice.TryGetProperty("text", out JsonElement text)
                    && text.ValueKind == JsonValueKind.String)
                {
                    return text.GetString();
                }
            }
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string ExtractProviderError(string body)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(body);
            if (document.RootElement.TryGetProperty("error", out JsonElement error))
            {
                return Truncate(ExtractErrorMessage(error), 300);
            }
        }
        catch (JsonException)
        {
            // 非 JSON 响应，直接截断返回
        }
        return Truncate(body, 300);
    }

    private static string ExtractErrorMessage(JsonElement error)
    {
        if (error.ValueKind == JsonValueKind.String)
        {
            return error.GetString() ?? "未知错误";
        }
        if (error.TryGetProperty("message", out JsonElement message)
            && message.ValueKind == JsonValueKind.String)
        {
            return message.GetString() ?? "未知错误";
        }
        return error.ToString();
    }

    private static string Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }
        return value.Length <= maxLength ? value : value[..maxLength] + "…";
    }

    /// <summary>
    /// 请求时复核 AI 接口地址；开发/测试允许 localhost，其它环境走公网校验。
    /// </summary>
    private static bool IsBaseUrlAllowed(string? baseUrl, IWebHostEnvironment environment, out string reason)
    {
        reason = string.Empty;
        if (string.IsNullOrWhiteSpace(baseUrl)
            || !Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? uri))
        {
            reason = "URL 格式不正确";
            return false;
        }

        bool isLocal = uri.IsLoopback
            || uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
            || uri.Host.EndsWith(".local", StringComparison.OrdinalIgnoreCase);
        if (isLocal)
        {
            if (environment.IsDevelopment() || environment.IsEnvironment("Test"))
            {
                return true;
            }
            reason = "生产环境不允许访问本地地址";
            return false;
        }

        return OutboundUrlGuard.IsAllowed(baseUrl, out reason);
    }
}

/// <summary>
/// AI 流式事件：Delta 为增量文本，Error 为错误信息
/// </summary>
public sealed record AiStreamEvent(string? Delta = null, string? Error = null);
