using Blog.Fu.API.Services.AI;
using Blog.Fu.API.Utilities.AOPFilter.Attributes;
using Blog.Fu.Entities.DomainModels.Account;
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
        _ = app.MapPost("/api/ai/chat", async (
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

                AiChatRequestDto? request = await ReadRequestAsync(context);
                if (request is null)
                {
                    return Results.BadRequest(new { message = "请求格式不正确" });
                }

                await WriteStreamAsync(context, chatService.StreamAsync(request, admin: false, context.RequestAborted));
                return Results.Empty;
            })
            .WithMetadata(new AnonymityAttribute());

        _ = app.MapPost("/api/ai/admin/chat", async (
                HttpContext context,
                AiChatService chatService,
                BlogDBContext dbContext) =>
            {
                if (!await IsAdminAsync(context, dbContext))
                {
                    return Results.Json(new { message = "无权访问" }, statusCode: StatusCodes.Status403Forbidden);
                }

                AiChatRequestDto? request = await ReadRequestAsync(context);
                if (request is null)
                {
                    return Results.BadRequest(new { message = "请求格式不正确" });
                }

                await WriteStreamAsync(context, chatService.StreamAsync(request, admin: true, context.RequestAborted));
                return Results.Empty;
            });
    }

    private static async Task<AiChatRequestDto?> ReadRequestAsync(HttpContext context)
    {
        try
        {
            // 修改人：fgz 修改时间：2026-12-05 10:20
            // 修改内容：显式按 Web 默认（camelCase、大小写不敏感）反序列化，
            //           避免最小 API 与项目全局 JsonOptions 组合时绑定失败。
            string body = await new StreamReader(context.Request.Body, Encoding.UTF8)
                .ReadToEndAsync(context.RequestAborted);
            if (string.IsNullOrWhiteSpace(body))
            {
                return null;
            }
            return JsonSerializer.Deserialize<AiChatRequestDto>(
                body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        }
        catch (JsonException)
        {
            return null;
        }
        catch (IOException)
        {
            return null;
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
        string? rawUser = context.User.Claims
            .FirstOrDefault(x => x.Type == "User")?.Value;
        User? user = rawUser?.ToObject<User>();
        if (user?.ID is null)
        {
            return false;
        }

        IQueryable<Guid?> roleIds = dbContext.UserRoles
            .Where(x => x.UserId == user.ID && !x.IsDeleted)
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
