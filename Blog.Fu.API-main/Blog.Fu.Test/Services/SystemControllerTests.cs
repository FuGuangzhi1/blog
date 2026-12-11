using System.Text;

using Blog.Fu.API.SystemControllers;
using Blog.Fu.Common.Helper.Barcode;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-10 19:18
// 新增内容：文件工具与二维码/代码生成 SystemController 的边界测试，补足工具链覆盖率。
[TestClass]
public sealed class SystemControllerTests
{
    private static FormFile CreateFile(string name, string content)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(content);
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, name, name);
    }

    [TestMethod]
    public void FileController_ZipRoundTripAndInvalidDownload()
    {
        using TestWebHostEnvironment environment = new();
        FileController controller = new(environment);

        FormFile source = CreateFile("a.txt", "hello-zip");
        IActionResult zipped = controller.FileToZip(source, null);
        FileContentResult zipResult = (FileContentResult)zipped;
        Assert.IsTrue(zipResult.FileContents.Length > 0);

        byte[] zipBytes = zipResult.FileContents;
        FormFile zipFile = new(new MemoryStream(zipBytes), 0, zipBytes.Length, "a.zip", "a.zip");
        IActionResult extracted = controller.ZipToFile(zipFile);
        Assert.AreEqual(200, ActionResultReader.StatusCode(extracted));
        Assert.IsTrue(System.IO.File.Exists(Path.Combine(environment.ContentRootPath, "App_Data", "zip", "a.txt")));

        IActionResult invalidKey = controller.FileDownload("../etc/passwd");
        Assert.AreEqual(400, ActionResultReader.StatusCode(invalidKey));

        IActionResult missing = controller.FileDownload("no-such-video");
        Assert.AreEqual(400, ActionResultReader.StatusCode(missing));
    }

    [TestMethod]
    public void QrCodeController_ClampsSizeAndRejectsEmptyContent()
    {
        QRCodeController controller = new();

        IActionResult result = controller.GetQRCode("hello", 99999, -1);
        FileContentResult file = (FileContentResult)result;
        Assert.IsTrue(file.FileContents.Length > 0);

        _ = Assert.ThrowsException<ArgumentException>(() => controller.GetQRCode("", 200, 200));
        _ = Assert.ThrowsException<ArgumentException>(
            () => BarcodeHelper.CreateQRCode(new string('x', 2049), 200, 200));
    }

    [TestMethod]
    public void BuilderController_RejectsInProductionAndInvalidNames()
    {
        using TestWebHostEnvironment production = new("Production");
        BuilderController prodController = new(production);
        IActionResult denied = prodController.CreateCode(["Demo"]);
        Assert.AreEqual(403, ActionResultReader.StatusCode(denied));

        using TestWebHostEnvironment test = new();
        BuilderController testController = new(test);
        IActionResult invalid = testController.CreateCode(["../evil"]);
        Assert.AreEqual(400, ActionResultReader.StatusCode(invalid));

        string templateDir = Path.Combine(test.WebRootPath, "Template");
        _ = Directory.CreateDirectory(templateDir);
        System.IO.File.WriteAllText(Path.Combine(templateDir, "TemplateService.txt"), "class $Template$ { }", Encoding.UTF8);
        System.IO.File.WriteAllText(Path.Combine(templateDir, "ITemplateInterface.txt"), "interface I$Template$ { }", Encoding.UTF8);

        IActionResult created = testController.CreateCode(["Demo"]);
        Assert.AreEqual(200, ActionResultReader.StatusCode(created));
        Assert.IsTrue(System.IO.File.Exists(Path.Combine(test.ContentRootPath, "Services", "DemoService.cs")));
        Assert.IsTrue(System.IO.File.Exists(Path.Combine(test.ContentRootPath, "Interfaces", "IDemoInterface.cs")));
    }
}
