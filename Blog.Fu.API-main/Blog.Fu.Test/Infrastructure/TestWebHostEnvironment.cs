using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace Blog.Fu.Test.Infrastructure;

// 新增人：fgz
// 新增时间：2026-12-10 19:15
// 新增内容：测试用 IWebHostEnvironment，指向临时目录，供文件/代码生成类服务测试使用。
internal sealed class TestWebHostEnvironment : IWebHostEnvironment, IDisposable
{
    public TestWebHostEnvironment(string environmentName = "Test")
    {
        EnvironmentName = environmentName;
        string root = Path.Combine(Path.GetTempPath(), "blog-test-" + Guid.NewGuid().ToString("N"));
        _ = Directory.CreateDirectory(root);
        ContentRootPath = root;
        WebRootPath = root;
    }

    public string EnvironmentName { get; set; }
    public string ApplicationName { get; set; } = "Blog.Fu.Test";
    public string WebRootPath { get; set; }
    public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    public string ContentRootPath { get; set; }
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();

    public void Dispose()
    {
        if (Directory.Exists(ContentRootPath))
        {
            Directory.Delete(ContentRootPath, recursive: true);
        }
    }
}
