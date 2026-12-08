namespace Blog.Fu.EFCore.Interceptor;

// 新增人：fgz
// 新增时间：2026-12-08 12:45
// 新增内容：审计拦截器需要的当前用户信息抽象。EFCore 层不再直接依赖
//           Microsoft.AspNetCore.Http/IHttpContextAccessor，由 API 层实现。
public interface IAuditUserContext
{
    Guid? UserId { get; }

    string? UserName { get; }
}
