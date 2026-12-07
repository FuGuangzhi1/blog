using System.Text;

using Blog.Fu.API.Services.Demo;
using Blog.Fu.Entities.DtoModels.Demo;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-08 10:10
// 新增内容：功能演示模块测试：CRUD、分页搜索、软删除和上传白名单/落盘。
[TestClass]
public sealed class DemoItemServiceTests
{
    private ServiceTestDb _db = null!;
    private string _webRoot = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new ServiceTestDb();
        _webRoot = Path.Combine(Path.GetTempPath(), $"demo-webroot-{Guid.NewGuid():N}");
        _ = Directory.CreateDirectory(_webRoot);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _db.Dispose();
        if (Directory.Exists(_webRoot))
        {
            Directory.Delete(_webRoot, recursive: true);
        }
    }

    private DemoItemService CreateService()
    {
        return new DemoItemService(_db.Context, new TestWebHostEnvironment(_webRoot));
    }

    [TestMethod]
    public async Task CrudAndPaging_Work()
    {
        DemoItemService service = CreateService();
        IActionResult created = await service.CreateAsync(new DemoItemSaveDto
        {
            Title = " 第一条 ",
            Content = "内容",
            IsEnabled = true
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(created));
        Guid id = ActionResultReader.Body(created).GetProperty("Data").GetProperty("id").GetGuid();

        IActionResult list = await service.GetListAsync(page: 1, size: 10, keyword: "第一");
        Assert.AreEqual(200, ActionResultReader.StatusCode(list));
        Assert.AreEqual(1, ActionResultReader.Body(list).GetProperty("Data").GetProperty("total").GetInt32());

        IActionResult detail = await service.GetAsync(id);
        Assert.AreEqual(200, ActionResultReader.StatusCode(detail));
        Assert.AreEqual("第一条", ActionResultReader.Body(detail).GetProperty("Data").GetProperty("Title").GetString());

        IActionResult updated = await service.UpdateAsync(id, new DemoItemSaveDto
        {
            Title = "修改后",
            Content = "新内容",
            IsEnabled = false
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(updated));
        Assert.IsFalse(_db.Context.DemoItems.Single(x => x.ID == id).IsEnabled);

        IActionResult deleted = await service.DeleteAsync(id);
        Assert.AreEqual(200, ActionResultReader.StatusCode(deleted));
        Assert.IsTrue(_db.Context.DemoItems.IgnoreQueryFilters().Single(x => x.ID == id).IsDeleted);
        Assert.AreEqual(404, ActionResultReader.StatusCode(await service.GetAsync(id)));
    }

    [TestMethod]
    public async Task Upload_AcceptsWhitelistedFile()
    {
        DemoItemService service = CreateService();
        byte[] content = Encoding.UTF8.GetBytes("demo attachment");
        FormFile file = new(new MemoryStream(content), 0, content.Length, "note.txt", "note.txt");

        IActionResult result = await service.UploadAsync(file);

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        string url = ActionResultReader.Body(result).GetProperty("Data").GetProperty("Url").GetString()!;
        StringAssert.StartsWith(url, "/demo/");
        string localPath = Path.Combine(_webRoot, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        Assert.IsTrue(File.Exists(localPath));
        CollectionAssert.AreEqual(content, await File.ReadAllBytesAsync(localPath));
    }

    [TestMethod]
    public async Task Upload_RejectsInvalidExtensionAndEmptyFile()
    {
        DemoItemService service = CreateService();
        byte[] content = Encoding.UTF8.GetBytes("x");
        FormFile exe = new(new MemoryStream(content), 0, content.Length, "bad.exe", "bad.exe");
        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.UploadAsync(exe)));

        FormFile empty = new(new MemoryStream(), 0, 0, "empty.txt", "empty.txt");
        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.UploadAsync(empty)));
    }

    private sealed class TestWebHostEnvironment(string webRoot) : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "Blog.Fu.Test";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = webRoot;
        public string EnvironmentName { get; set; } = "Test";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = webRoot;
    }
}
