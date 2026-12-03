namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
internal record struct Rolemanagement(string RoleName);
/// <summary>
///可以通过ActionFilter 拦截 每个执行的方法进行一系列的操作，比如：执行操作日志、参数验证，权限控制 等一系列操作。
/// </summary>
[AttributeUsage(AttributeTargets.All)]
internal sealed class CustomActionFilterAttribute : ActionFilterAttribute
{

}

