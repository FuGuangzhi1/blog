namespace Blog.Fu.API.SystemControllers;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <remarks>
/// Template replacement generates interfaces and services
/// </remarks>
/// <param name="hostingEnvironment"></param>
// 修改人：fgz
// 修改时间：2026-12-07 09:40
// 修改内容：SystemFilter(依赖 Boss 应急 key)已移除；代码生成属于管理操作，
//           改为要求真实“主角”角色，未登录返回 401、普通用户返回 403。
public sealed class BuilderController(IWebHostEnvironment hostingEnvironment) : IAutoApi
{

    private IWebHostEnvironment HostingEnvironment { get; } = hostingEnvironment;

    /// <summary>
    /// Create demo table service and interface
    /// </summary>
    /// <param name="entityNames"></param>
    /// <returns></returns>
    public IActionResult CreateCode(IEnumerable<string> entityNames)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 18:14
        // 修改内容：entityNames 被直接用于输出文件路径，传入 ..\ 或 API\Account 可覆盖任意源码文件；
        //           增加实体名白名单校验，两个生成接口共用。
        if (!entityNames.All(IsValidEntityName))
        {
            return Error(message: "实体名只能由字母、数字、下划线组成，且不能以数字开头", state: 400);
        }

        string webRootPath = HostingEnvironment.WebRootPath;
        string basePath = HostingEnvironment.ContentRootPath;
        Enumerable
            .Empty<(string, string)>()
            .Append(
                (
                    $@"{webRootPath}\Template\TemplateService.txt",
                    $@"{basePath}\Services\TemplateService.cs"
                )
            )
            .Append(
                (
                    $@"{webRootPath}\Template\ITemplateInterface.txt",
                    $@"{basePath}\Interfaces\ITemplateInterface.cs"
                )
            )
            .SelectMany(
                templateAndPath => entityNames.Select(entityName => (templateAndPath, entityName))
            )
            .MyForEach(
                x =>
                    File.WriteAllLines(
                        path: x.templateAndPath.Item2.Replace("Template", x.entityName),
                        contents: File.ReadAllLines(x.templateAndPath.Item1, Encoding.UTF8)
                            .Select(
                                s =>
                                    s.Replace("$Template$", x.entityName)
                                        .Replace("$template$", x.entityName.ToFirstCharLower())
                            ),
                        encoding: Encoding.UTF8
                    )
            );
        return Succee(message: "文件生成成功");
    }
    /// <summary>
    /// Create demo table service and interface
    /// </summary>
    /// <param name="entityNames"></param>
    /// <returns></returns>
    public IActionResult CreateCodeV2(IEnumerable<string> entityNames)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 18:15
        // 修改内容：与 CreateCode 相同的路径穿越风险，复用实体名校验。
        if (!entityNames.All(IsValidEntityName))
        {
            return Error(message: "实体名只能由字母、数字、下划线组成，且不能以数字开头", state: 400);
        }

        var (webRootPath, basePath) = (HostingEnvironment.WebRootPath, HostingEnvironment.ContentRootPath);
        var urlOragrin = new (string, string)[]{  (
                    $@"{webRootPath}\Template\TemplateService.txt",
                    $@"{basePath}\Services\TemplateService.cs"
                ),  (
                    $@"{webRootPath}\Template\ITemplateInterface.txt",
                    $@"{basePath}\Interfaces\ITemplateInterface.cs"
                )};
        foreach (var ((inUrl, outUrl), entityName) in urlOragrin.SelectMany(templateAndPath => entityNames.Select(entityName => (templateAndPath, entityName))))
        {

            var contents = File.ReadAllLines(inUrl, Encoding.UTF8)
                       .Select(s => s.Replace("$Template$", entityName)
                                             .Replace("$template$", entityName.ToFirstCharLower()));

            File.WriteAllLines(
                   path: outUrl.Replace("Template", entityName),
                   contents: contents,
                   encoding: Encoding.UTF8
               );
        }

        return Succee(message: "文件生成成功");
    }

    // 新增人：fgz
    // 新增时间：2026-12-03 18:15
    // 新增内容：代码生成实体名校验，避免路径穿越与源码覆盖。
    private static bool IsValidEntityName(string entityName)
    {
        return !string.IsNullOrWhiteSpace(entityName)
            && entityName.Length <= 64
            && System.Text.RegularExpressions.Regex.IsMatch(entityName, "^[A-Za-z][A-Za-z0-9_]*$");
    }
}
