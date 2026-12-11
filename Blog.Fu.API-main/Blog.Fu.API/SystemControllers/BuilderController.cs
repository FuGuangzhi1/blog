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

    // 新增人：fgz
    // 新增时间：2026-12-10 16:40
    // 新增内容：代码生成会直接写源码目录，仅在 Development/Test 开放，生产环境返回 403。
    private IActionResult? EnsureDevelopmentOnly()
    {
        return HostingEnvironment.IsDevelopment() || HostingEnvironment.IsEnvironment("Test")
            ? null
            : Error(message: "代码生成仅允许在开发/测试环境使用", state: 403);
    }

    /// <summary>
    /// Create demo table service and interface
    /// </summary>
    /// <param name="entityNames"></param>
    /// <returns></returns>
    public IActionResult CreateCode(IEnumerable<string> entityNames)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 16:40
        // 修改内容：增加环境限制；输出路径改用 Path.Combine，避免 Linux 下反斜杠失效。
        IActionResult? environmentCheck = EnsureDevelopmentOnly();
        if (environmentCheck is not null)
        {
            return environmentCheck;
        }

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
        (string TemplatePath, string OutputPattern)[] files =
        [
            (Path.Combine(webRootPath, "Template", "TemplateService.txt"), "TemplateService.cs"),
            (Path.Combine(webRootPath, "Template", "ITemplateInterface.txt"), "ITemplateInterface.cs")
        ];

        foreach ((string templatePath, string outputPattern) in files)
        {
            string[] templateLines = File.ReadAllLines(templatePath, Encoding.UTF8);
            foreach (string entityName in entityNames)
            {
                string outputName = outputPattern.Replace("Template", entityName, StringComparison.Ordinal);
                string outputDirectory = outputName.StartsWith('I') && outputName.Contains("Interface", StringComparison.Ordinal)
                    ? Path.Combine(basePath, "Interfaces")
                    : Path.Combine(basePath, "Services");
                _ = Directory.CreateDirectory(outputDirectory);
                File.WriteAllLines(
                    path: Path.Combine(outputDirectory, outputName),
                    contents: templateLines.Select(s => s.Replace("$Template$", entityName)
                        .Replace("$template$", entityName.ToFirstCharLower())),
                    encoding: Encoding.UTF8);
            }
        }
        return Success(message: "文件生成成功");
    }
    /// <summary>
    /// Create demo table service and interface
    /// </summary>
    /// <param name="entityNames"></param>
    /// <returns></returns>
    public IActionResult CreateCodeV2(IEnumerable<string> entityNames)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 16:40
        // 修改内容：与 CreateCode 共用环境限制和跨平台路径处理，避免 Linux 下生成失败。
        IActionResult? environmentCheck = EnsureDevelopmentOnly();
        if (environmentCheck is not null)
        {
            return environmentCheck;
        }

        // 修改人：fgz
        // 修改时间：2026-12-03 18:15
        // 修改内容：与 CreateCode 相同的路径穿越风险，复用实体名校验。
        if (!entityNames.All(IsValidEntityName))
        {
            return Error(message: "实体名只能由字母、数字、下划线组成，且不能以数字开头", state: 400);
        }

        string webRootPath = HostingEnvironment.WebRootPath;
        string basePath = HostingEnvironment.ContentRootPath;
        (string TemplatePath, string OutputPattern)[] files =
        [
            (Path.Combine(webRootPath, "Template", "TemplateService.txt"), "TemplateService.cs"),
            (Path.Combine(webRootPath, "Template", "ITemplateInterface.txt"), "ITemplateInterface.cs")
        ];

        foreach ((string templatePath, string outputPattern) in files)
        {
            string[] templateLines = File.ReadAllLines(templatePath, Encoding.UTF8);
            foreach (string entityName in entityNames)
            {
                string outputName = outputPattern.Replace("Template", entityName, StringComparison.Ordinal);
                string outputDirectory = outputName.Contains("Interface", StringComparison.Ordinal)
                    ? Path.Combine(basePath, "Interfaces")
                    : Path.Combine(basePath, "Services");
                _ = Directory.CreateDirectory(outputDirectory);
                File.WriteAllLines(
                    path: Path.Combine(outputDirectory, outputName),
                    contents: templateLines.Select(s => s.Replace("$Template$", entityName)
                        .Replace("$template$", entityName.ToFirstCharLower())),
                    encoding: Encoding.UTF8);
            }
        }

        return Success(message: "文件生成成功");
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
