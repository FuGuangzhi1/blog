namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// cache Filter，use cache
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class CustomResourceFilterAttribute(IMemoryCache cache) : Attribute, IResourceFilter
{
    public void OnResourceExecuted(ResourceExecutedContext context)
    {
        PathString path = context.HttpContext.Request.Path;
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        string? route = context.HttpContext.Request.QueryString.Value;
        string key = path + route;
        _ = cache.Set(key, context.Result, TimeSpan.FromHours(1));
    }

    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        PathString path = context.HttpContext.Request.Path;
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        string? route = context.HttpContext.Request.QueryString.Value;
        string key = path + route;
        if (cache.TryGetValue(key, out object? value))
        {
            context.Result = value as ActionResult;
        }
    }
}

