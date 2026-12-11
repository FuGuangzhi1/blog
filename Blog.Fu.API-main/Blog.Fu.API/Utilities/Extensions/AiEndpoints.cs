using Blog.Fu.API.Utilities.Auth;
using Blog.Fu.API.Services.AI;
using Blog.Fu.Entities.DtoModels.Ai;

namespace Blog.Fu.API.Utilities.Extensions;

// 新增人：fgz
// 新增时间：2026-12-05 09:20
// 新增内容：AI 对话的 SSE 端点。
//           前台 /api/ai/chat 匿名可用并按 IP 限流；后台 /api/ai/admin/chat 需要“主角”角色。
/// <summary>
/// AI SSE 对话端点
/// </summary>
public static class AiEndpoints
{
    private const int PublicRequestsPerWindow = 20;
    private static readonly TimeSpan PublicWindow = TimeSpan.FromMinutes(10);

    /// <summary>
    /// 注册 AI 对话端点
    /// </summary>
    public static void MapAiEndpoints(this WebApplication app)
    {
        _ = app.MapPost("/api/v1/ai/chat", async (
                HttpContext context,
                AiChatService chatService,
                IMemoryCache memoryCache) =>
            {
                if (context.Request.ContentLength > 64_000)
                {
                    return Results.Json(new { message = "请求内容过大" }, statusCode: StatusCodes.Status413PayloadTooLarge);
                }
                if (!AiRateLimit.Allow(memoryCache, context, PublicRequestsPerWindow, PublicWindow))
                {
                    return Results.Json(new { message = "AI 助手请求过于频繁，请稍后再试" }, statusCode: StatusCodes.Status429TooManyRequests);
                }

                AiChatRequestDto? request;
                bool tooLarge;
                (request, tooLarge) = await ReadRequestAsync(context);
                if (tooLarge)
                {
                    return Results.Json(new { message = "请求内容过大" }, statusCode: StatusCodes.Status413PayloadTooLarge);
                }
                if (request is null)
                {
                    return Results.BadRequest(new { message = "请求格式不正确" });
                }

                await WriteStreamAsync(context, chatService.StreamAsync(request, admin: false, context.RequestAborted));
                return Results.Empty;
            })
            .WithSummary("AI 对话（匿名流式）")
            .WithMetadata(new AnonymityAttribute());

        _ = app.MapPost("/api/v1/ai/admin/chat", async (
                HttpContext context,
                AiChatService chatService,
                BlogDBContext dbContext) =>
            {
                if (!await IsAdminAsync(context, dbContext))
                {
                    return Results.Json(new { message = "无权访问" }, statusCode: StatusCodes.Status403Forbidden);
                }

                AiChatRequestDto? request;
                bool tooLarge;
                (request, tooLarge) = await ReadRequestAsync(context);
                if (tooLarge)
                {
                    return Results.Json(new { message = "请求内容过大" }, statusCode: StatusCodes.Status413PayloadTooLarge);
                }
                if (request is null)
                {
                    return Results.BadRequest(new { message = "请求格式不正确" });
                }

                await WriteStreamAsync(context, chatService.StreamAsync(request, admin: true, context.RequestAborted));
                return Results.Empty;
            })
            .WithSummary("AI 对话（后台流式）");
    }

    private static async Task<(AiChatRequestDto? Request, bool TooLarge)> ReadRequestAsync(HttpContext context)
    {
        const int maxBodyBytes = 64_000;
        try
        {
            // 修改人：fgz
            // 修改时间：2026-12-10 17:17
            // 修改内容：原实现只检查 Content-Length，chunked 请求可绕过；改为按流读取并在 64KB 处中止。
            using MemoryStream buffer = new();
            byte[] chunk = new byte[8192];
            int total = 0;
            int read;
            while ((read = await context.Request.Body.ReadAsync(chunk, context.RequestAborted)) > 0)
            {
                total += read;
                if (total > maxBodyBytes)
                {
                    return (null, true);
                }

                buffer.Write(chunk, 0, read);
            }

            string body = Encoding.UTF8.GetString(buffer.ToArray());
            if (string.IsNullOrWhiteSpace(body))
            {
                return (null, false);
            }

            return (JsonSerializer.Deserialize<AiChatRequestDto>(
                body, new JsonSerializerOptions(JsonSerializerDefaults.Web)), false);
        }
        catch (JsonException)
        {
            return (null, false);
        }
        catch (IOException)
        {
            return (null, false);
        }
    }

    private static async Task WriteStreamAsync(HttpContext context, IAsyncEnumerable<AiStreamEvent> events)
    {
        context.Response.StatusCode = StatusCodes.Status200OK;
        context.Response.ContentType = "text/event-stream; charset=utf-8";
        context.Response.Headers.CacheControl = "no-cache";
        context.Response.Headers["X-Accel-Buffering"] = "no";
        await context.Response.StartAsync(context.RequestAborted);

        try
        {
            await foreach (AiStreamEvent streamEvent in events.WithCancellation(context.RequestAborted))
            {
                if (!string.IsNullOrEmpty(streamEvent.Error))
                {
                    await WriteEventAsync(context, new { error = streamEvent.Error });
                    break;
                }
                if (!string.IsNullOrEmpty(streamEvent.Delta))
                {
                    await WriteEventAsync(context, new { delta = streamEvent.Delta });
                }
            }
            await context.Response.WriteAsync("data: [DONE]\n\n", context.RequestAborted);
            await context.Response.Body.FlushAsync(context.RequestAborted);
        }
        catch (OperationCanceledException)
        {
            // 客户端主动断开，无需处理。
        }
    }

    private static async Task WriteEventAsync(HttpContext context, object payload)
    {
        string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        await context.Response.WriteAsync($"data: {json}\n\n", context.RequestAborted);
        await context.Response.Body.FlushAsync(context.RequestAborted);
    }

    private static async Task<bool> IsAdminAsync(HttpContext context, BlogDBContext dbContext)
    {
        Guid userId = context.User.GetUserId();
        if (userId == Guid.Empty)
        {
            return false;
        }
        if (context.User.IsAdmin())
        {
            return true;
        }

        IQueryable<Guid?> roleIds = dbContext.UserRoles
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .Select(x => x.RoleId);
        return await dbContext.Roles
            .AnyAsync(x => roleIds.Contains(x.ID) && x.RoleName == "主角" && !x.IsDeleted);
    }
}

// 新增人：fgz 新增时间：2026-12-05 09:20
// 新增内容：AI 匿名接口的内存限流，按 IP 固定窗口计数。
internal static class AiRateLimit
{
    public static bool Allow(IMemoryCache cache, HttpContext context, int limit, TimeSpan window)
    {
        string ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        string key = $"ai:rate:{ip}";
        int count = cache.TryGetValue(key, out int current) ? current : 0;
        if (count >= limit)
        {
            return false;
        }
        cache.Set(key, count + 1, window);
        return true;
    }
}
