using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Blog.Fu.API.Utilities.Extensions;

// 新增人：fgz
// 新增时间：2026-12-11 09:35
// 新增内容：把所有以 api/ 开头的控制器路由统一挂到 api/v1/ 下。
//           旧路径由 ApiVersionRewrite 中间件内部重写，避免破坏已有客户端。
internal sealed class ApiVersionPrefixConvention : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        foreach (ControllerModel controller in application.Controllers)
        {
            foreach (SelectorModel selector in controller.Selectors)
            {
                string? template = selector.AttributeRouteModel?.Template;
                if (string.IsNullOrWhiteSpace(template)
                    || !template.StartsWith("api/", StringComparison.OrdinalIgnoreCase)
                    || template.StartsWith("api/v1/", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                selector.AttributeRouteModel!.Template = "api/v1/" + template[4..];
            }
        }
    }
}
