using Microsoft.AspNetCore.Mvc.ModelBinding;

using static Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// 模型验证错误返回格式
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Module)]
internal sealed class ValidateModelAttribute : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.ModelState.IsValid)
        {
            List<string> sb = [];
            // 获取所有错误的Key
            KeyEnumerable Keys = context.ModelState.Keys;
            // 获取每一个key对应的ModelStateDictionary
            foreach (string key in Keys)
            {
                List<ModelError> errors = [.. context.ModelState[key]!.Errors];
                // 将错误描述添加到sb中
                foreach (ModelError? error in errors)
                {
                    sb.Add(error.ErrorMessage);
                }
            }
            string errorResult = sb.ListToString();
            if (sb.Count > 0)
            {
                context.Result = Warning(message: errorResult);
                return;
            }
        }
        foreach ((string _, object? Value) in context.ActionArguments)
        {
            switch (Value)
            {
                case Array array:
                    if (array.Length <= 0)
                    {
                        context.HttpContext.Response.StatusCode = 400;
                        return;
                    }
                    break;
                case IEnumerable<Entities.DomainModels.BaseModel> list:
                    if (!list.Any())
                    {
                        context.HttpContext.Response.StatusCode = 400;
                        return;
                    }
                    break;
                case IEnumerable<Guid> list:
                    if (!list.Any())
                    {
                        context.HttpContext.Response.StatusCode = 400;
                        return;
                    }
                    break;
            }
        }
        await base.OnActionExecutionAsync(context, next);
    }
}
