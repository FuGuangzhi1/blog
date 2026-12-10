using Blog.Fu.Common.Helper.Net;
using Blog.Fu.EFCore.Data.DefaultDataConfig;
using Blog.Fu.Entities.DomainModels.Ai;
using Blog.Fu.Entities.DtoModels.Ai;

namespace Blog.Fu.API.Services.AI;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

// 新增人：fgz
// 新增时间：2026-12-05 09:20
// 新增内容：AI 设置读写与连接测试。Key 只写不读，接口返回掩码；
//           接口地址默认只允许公网 HTTP(S)，开发环境允许 localhost（Ollama 等本地模型）。
/// <summary>
/// AI 设置服务
/// </summary>
/// <param name="dbContext"></param>
/// <param name="secretProtector"></param>
/// <param name="providerClient"></param>
/// <param name="environment"></param>
/// <param name="httpContextAccessor"></param>
public sealed class AiSettingService(
    BlogDBContext dbContext,
    AiSecretProtector secretProtector,
    AiProviderClient providerClient,
    IWebHostEnvironment environment,
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    /// <summary>
    /// 获取 AI 配置（Key 仅返回掩码）
    /// </summary>
    public async Task<IActionResult> GetSettingAsync()
    {
        AiSetting? setting = await dbContext.AiSettings
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .FirstOrDefaultAsync();

        string key = secretProtector.Unprotect(setting?.ApiKeyCipher);
        return Success(data: new
        {
            configured = setting is not null,
            provider = setting?.Provider ?? "openai-compatible",
            baseUrl = setting?.BaseUrl ?? "https://api.openai.com/v1",
            model = setting?.Model ?? "gpt-4o-mini",
            apiKeyMasked = MaskKey(key),
            hasKey = !string.IsNullOrEmpty(key),
            temperature = setting?.Temperature ?? 0.7,
            maxTokens = setting?.MaxTokens ?? 800,
            systemPrompt = setting?.SystemPrompt ?? string.Empty,
            isEnabled = setting?.IsEnabled ?? true,
            updateTime = setting?.UpdateTime
        });
    }

    /// <summary>
    /// 保存 AI 配置
    /// </summary>
    public async Task<IActionResult> SaveSettingAsync(AiSettingDto dto)
    {
        string baseUrl = (dto.BaseUrl ?? string.Empty).Trim().TrimEnd('/');
        string model = (dto.Model ?? string.Empty).Trim();
        if (baseUrl.Length == 0)
        {
            return Error(message: "接口地址不能为空", state: 400);
        }
        if (model.Length == 0)
        {
            return Error(message: "模型名称不能为空", state: 400);
        }
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return Error(message: "接口地址必须是 http/https URL", state: 400);
        }

        bool isLocal = uri.IsLoopback
                       || uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                       || uri.Host.EndsWith(".local", StringComparison.OrdinalIgnoreCase);
        if (isLocal)
        {
            if (!environment.IsDevelopment())
            {
                return Error(message: "生产环境不允许使用 localhost/内网地址，请填写公网 HTTPS 接口", state: 400);
            }
        }
        else if (!OutboundUrlGuard.IsAllowed(baseUrl, out string reason))
        {
            return Error(message: $"接口地址不安全：{reason}", state: 400);
        }

        AiSetting? setting = await dbContext.AiSettings
            .AsTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .FirstOrDefaultAsync();
        if (setting is null)
        {
            setting = new AiSetting
            {
                ID = GuidHelper.GetNewSqlGuid()
            };
            setting.InitDomainEntity();
            _ = await dbContext.AiSettings.AddAsync(setting);
        }

        setting.Provider = string.IsNullOrWhiteSpace(dto.Provider) ? "openai-compatible" : dto.Provider.Trim();
        setting.BaseUrl = baseUrl;
        setting.Model = model;
        setting.Temperature = Math.Clamp(dto.Temperature, 0, 2);
        setting.MaxTokens = Math.Clamp(dto.MaxTokens <= 0 ? 800 : dto.MaxTokens, 16, 8192);
        setting.SystemPrompt = string.IsNullOrWhiteSpace(dto.SystemPrompt)
            ? "你是付少博客的 AI 助手。回答要简洁、准确、友好；优先使用提供的站点文章作为依据，资料不足时明确说明。"
            : dto.SystemPrompt.Trim();
        if (setting.SystemPrompt.Length > 4000)
        {
            setting.SystemPrompt = setting.SystemPrompt[..4000];
        }
        setting.IsEnabled = dto.IsEnabled;

        if (dto.ClearApiKey)
        {
            setting.ApiKeyCipher = string.Empty;
        }
        else if (!string.IsNullOrWhiteSpace(dto.ApiKey) && !dto.ApiKey.Contains("****", StringComparison.Ordinal))
        {
            setting.ApiKeyCipher = secretProtector.Protect(dto.ApiKey.Trim());
        }

        setting.UpdateTime = DateTime.Now;
        _ = await dbContext.SaveChangesAsync();
        return Success(message: "AI 配置已保存");
    }

    /// <summary>
    /// 测试连接
    /// </summary>
    public async Task<IActionResult> TestConnectionAsync()
    {
        AiSetting? setting = await dbContext.AiSettings
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsEnabled)
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .FirstOrDefaultAsync();
        if (setting is null)
        {
            return Error(message: "请先保存 AI 配置", state: 400);
        }

        string apiKey = secretProtector.Unprotect(setting.ApiKeyCipher);
        (bool ok, string message, int latency) = await providerClient.TestAsync(
            setting, apiKey, HttpContext.RequestAborted);
        return ok
            ? Success(message: "连接成功", data: new { latencyMs = latency, reply = message })
            : Error(message: $"连接失败：{message}", state: 400);
    }

    private HttpContext HttpContext =>
        httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    private static string MaskKey(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return string.Empty;
        }
        if (key.Length <= 8)
        {
            return "****";
        }
        return $"{key[..3]}****{key[^4..]}";
    }
}
