using System.Net;
using System.Text.Json;

using Blog.Fu.Test.Integration;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Contract;

// 新增人：fgz
// 新增时间：2026-12-07 13:24
// 新增内容：动态 API 迁移的契约测试。基线从 Development 的 /swagger/v1/swagger.json 抓取，
//           后续把 Service-as-Controller 改成显式 Controller 时，必须保持 HTTP 动词与路径完全一致。
[TestClass]
public sealed class SwaggerContractTests
{
    private static ApiFactory _factory = null!;
    private static HttpClient _client = null!;

    [ClassInitialize]
    public static async Task ClassInitialize(TestContext context)
    {
        _ = context;
        _factory = new ApiFactory(enableSwagger: true);
        _client = _factory.CreateClient();

        using HttpResponseMessage response = await _client.GetAsync("/swagger/v1/swagger.json");
        Assert.AreEqual(
            HttpStatusCode.OK,
            response.StatusCode,
            await response.Content.ReadAsStringAsync());
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public async Task SwaggerRoutes_MatchBaseline()
    {
        string baselinePath = Path.Combine(AppContext.BaseDirectory, "Contract", "swagger-baseline.json");
        Assert.IsTrue(File.Exists(baselinePath), $"缺少路由基线文件：{baselinePath}");

        using JsonDocument baseline = JsonDocument.Parse(await File.ReadAllTextAsync(baselinePath));
        using HttpResponseMessage response = await _client.GetAsync("/swagger/v1/swagger.json");
        using JsonDocument current = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        HashSet<string> expected = ExtractOperations(baseline);
        HashSet<string> actual = ExtractOperations(current);

        // 修改人：fgz
        // 修改时间：2026-12-10 17:31
        // 修改内容：删除钉钉回调、通用 batchUpdate、测试用 testDL 与 getHandsomeBoy 后，基线 operation 数为 292。
        // 修改人：fgz
        // 修改时间：2026-12-21 17:50
        // 修改内容：新增标签、互动、评论审核、访问埋点、导入导出、AI 生成、友链与订阅等 27 个接口，基线更新为 321。
        // 修改人：fgz
        // 修改时间：2026-12-24 11:00
        // 修改内容：新增刷题、生活助手、AI 模拟面试与系统状态监控 22 个接口，基线更新为 343。
        Assert.AreEqual(343, expected.Count, "基线 operation 数量变化，请确认是否有意增删接口");
        List<string> missing = expected.Except(actual).OrderBy(x => x).ToList();
        List<string> added = actual.Except(expected).OrderBy(x => x).ToList();

        Assert.AreEqual(
            0,
            missing.Count,
            $"迁移后缺少 {missing.Count} 个接口：{string.Join(", ", missing.Take(20))}");
        Assert.AreEqual(
            0,
            added.Count,
            $"迁移后新增 {added.Count} 个未登记接口：{string.Join(", ", added.Take(20))}");

        // 新增人：fgz 新增时间：2026-12-11 10:26 新增内容：防止控制器注释再次丢失导致 Swagger 无接口说明。
        int summarized = current.RootElement.GetProperty("paths").EnumerateObject()
            .SelectMany(path => path.Value.EnumerateObject())
            .Count(operation => operation.Value.ValueKind == JsonValueKind.Object
                && operation.Value.TryGetProperty("summary", out JsonElement summary)
                && !string.IsNullOrWhiteSpace(summary.GetString()));
        Assert.IsTrue(summarized >= 250, $"Swagger summary 数量过少：{summarized}");
    }

    private static HashSet<string> ExtractOperations(JsonDocument document)
    {
        HashSet<string> operations = new(StringComparer.OrdinalIgnoreCase);
        foreach (JsonProperty path in document.RootElement.GetProperty("paths").EnumerateObject())
        {
            foreach (JsonProperty operation in path.Value.EnumerateObject())
            {
                if (operation.Name is "get" or "post" or "put" or "delete" or "patch")
                {
                    _ = operations.Add($"{operation.Name.ToUpperInvariant()} {path.Name}");
                }
            }
        }
        return operations;
    }
}
