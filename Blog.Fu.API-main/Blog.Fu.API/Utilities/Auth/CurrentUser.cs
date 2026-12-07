namespace Blog.Fu.API.Utilities.Auth;

// 新增人：fgz
// 新增时间：2026-12-07 14:09
// 新增内容：当前登录用户的只读抽象，供服务/过滤器统一读取，逐步替换散落的 claim 解析。
internal interface ICurrentUser
{
    bool IsAuthenticated { get; }

    Guid Id { get; }

    string? Account { get; }

    string? Name { get; }

    IReadOnlyList<string> Roles { get; }
}

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private System.Security.Claims.ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid Id => Principal?.GetUserId() ?? Guid.Empty;

    public string? Account => Principal?.GetAccount();

    public string? Name => Principal?.GetDisplayName();

    public IReadOnlyList<string> Roles => Principal?.GetRoles() ?? [];
}
