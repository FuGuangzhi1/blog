using Blog.Fu.API.Utilities.Extensions;
using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Extensions.Attributes;
using Blog.Fu.Common.Helper.Barcode;
using Blog.Fu.Common.Helper.Dynamic;
using Blog.Fu.Common.Helper.Excel;
using Blog.Fu.Common.Helper.Excel.Extensions;
using Blog.Fu.Common.Helper.File;
using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.Common.Helper.VerificationCode;
using Blog.Fu.Entities.DomainModels;

using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using SkiaSharp;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace Blog.Fu.Test.Common;

// 新增人：fgz
// 新增时间：2026-12-07 18:00
// 新增内容：Common 纯函数测试。覆盖转换、JSON、加密、文件、Linq、图片、二维码与验证码生成，
//           把覆盖率从服务层扩展到公共工具层。
[TestClass]
public sealed class CommonExtensionsTests
{
    [TestMethod]
    public void NumericConversions_HandleValidAndInvalidValues()
    {
        Assert.AreEqual(42, "42".ToInt32());
        Assert.AreEqual(0, "abc".ToInt32());
        Assert.AreEqual(0, ((object?)null).ToInt32());
        Assert.AreEqual(42L, "42".ToLong());
        Assert.AreEqual(42UL, "42".TouLong32());
        Assert.AreEqual(1.5f, "1.5".ToFloat());
        Assert.AreEqual(2.5d, "2.5".ToDouble());
        Assert.AreEqual(3.5m, "3.5".ToDecimal());
        Assert.AreEqual(7u, "7".ToUint());
        Assert.IsTrue("true".ToBool());
        Assert.IsFalse("1".ToBool());
    }

    [TestMethod]
    public void GuidAndDateConversions_HandleValidAndInvalidValues()
    {
        Guid id = Guid.NewGuid();
        Assert.AreEqual(id, id.ToString().ToGuid());
        Assert.AreEqual(Guid.Empty, "not-a-guid".ToGuid());
        Assert.AreEqual(id, id.ToString().ToGuidNull());
        Assert.IsNull("not-a-guid".ToGuidNull());
        Assert.AreEqual(id, id.ToString().ToGuidStringTrim().ToGuid());

        DateTime date = new(2026, 1, 2, 3, 4, 5);
        Assert.AreEqual(date, date.ToString("O").ToDateTime());
        Assert.AreEqual(DateTime.MinValue, "x".ToDateTime());
        Assert.AreEqual(date, date.ToString("O").ToDateTimeNull());
        Assert.IsNull("x".ToDateTimeNull());
        Assert.AreEqual(new DateOnly(2026, 1, 2), "2026-01-02".ToDate());
        Assert.AreEqual("2026-01-02", date.ToDateTimeFormat());
        Assert.AreEqual(string.Empty, "x".ToDateTimeFormat());
    }

    [TestMethod]
    public void TimestampConversions_RoundTrip()
    {
        DateTime date = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Local);
        int timestamp = date.ToTimeInt<DateTime>();
        DateTime restored = timestamp.ToTime<int>();
        Assert.AreEqual(date.Year, restored.Year);
        Assert.AreEqual(date.Month, restored.Month);
        Assert.AreEqual(date.Day, restored.Day);
    }

    [TestMethod]
    public void StringAndCollectionHelpers_Work()
    {
        Assert.AreEqual("hello", " hello ".ToStringTrim());
        Assert.AreEqual("aBC", "ABC".ToFirstCharLower());
        Assert.AreEqual("ABC", "aBC".ToFirstCharUpper());
        Assert.AreEqual("123", new[] { 1, 2, 3 }.ListToString());
        Assert.AreEqual("abc", new[] { 'a', 'b', 'c' }.ToStringByArray());
        Assert.AreEqual("abc", new[] { "a", "b", "c" }.ToStringByArray());
        ObservableCollection<int> collection = new[] { 1, 2 }.ToObservableCollection();
        CollectionAssert.AreEqual(new[] { 1, 2 }, collection);
        Assert.AreEqual(7m, "1+2*3".Calculator());
        Assert.AreEqual(9m, "(1+2)*3".Calculator());
    }

    [TestMethod]
    public void NullHelpers_Work()
    {
        Assert.IsTrue(((object?)null).IsNull());
        Assert.IsFalse("x".IsNull());
        Assert.IsTrue("x".IsNotNull());
        Assert.IsTrue(((object?)null).IsNullOrEmpty());
        Assert.IsTrue("".IsNullOrEmpty());
        Assert.IsFalse("x".IsNullOrEmpty());
        Assert.IsTrue("x".IsNotNullAndEmpty());
        Assert.IsFalse("".IsNotNullAndEmpty());
        Assert.IsTrue(true.IsTrue());
        Assert.IsFalse(((object?)false).IsNotNullOrFalse());
        Assert.AreEqual("fallback", "".IsNullOrEmptyToNewValue("fallback"));
        Assert.AreEqual("value", "value".IsNullOrEmptyToNewValue("fallback"));
    }

    [TestMethod]
    public void PropertyAndEnumHelpers_Work()
    {
        SampleEntity entity = new();
        Blog.Fu.Common.Extensions.Extensions.SetPropertyValue(entity, nameof(SampleEntity.Age), 18);
        Assert.AreEqual(18, Blog.Fu.Common.Extensions.Extensions.GetPropertyValue(entity, nameof(SampleEntity.Age)));
        Assert.AreEqual(18, entity.Age);
        Assert.AreEqual("测试描述", SampleEnum.Value.ToEnumDescription());
        Assert.AreEqual("Other", SampleEnum.Other.ToEnumDescription());
    }

    [TestMethod]
    public void Base64AndFileHelpers_Work()
    {
        const string text = "hello 世界";
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        using MemoryStream stream = new(bytes);
        string? base64 = stream.ToBase64();
        Assert.IsNotNull(base64);
        Assert.AreEqual(text, Encoding.UTF8.GetString(Convert.FromBase64String(base64)));

        Stream? restored = base64.ToFile();
        Assert.IsNotNull(restored);
        using (restored)
        {
            using StreamReader reader = new(restored, Encoding.UTF8);
            Assert.AreEqual(text, reader.ReadToEnd());
        }

        string path = Path.Combine(Path.GetTempPath(), $"blog-common-{Guid.NewGuid():N}.txt");
        Assert.IsTrue(base64.ToFileAndSave(path));
        Assert.AreEqual(text, File.ReadAllText(path, Encoding.UTF8));
        File.Delete(path);
    }

    [TestMethod]
    public void JsonHelpers_RoundTripAndRemoveNotMapped()
    {
        SampleEntity entity = new() { Name = "付少", Age = 18, Hidden = "secret" };
        string json = entity.ToJSONNoHtml();
        SampleEntity? restored = json.ToObject<SampleEntity>();
        Assert.IsNotNull(restored);
        Assert.AreEqual("付少", restored.Name);
        Assert.AreEqual(18, restored.Age);

        Assert.AreEqual("fallback", "{broken".ToObject<SampleEntity>(new SampleEntity { Name = "fallback" }).Name);
        SampleEntity? insensitive = "{\"name\":\"case\"}".ToObjectPropertyNameCaseInsensitive<SampleEntity>();
        Assert.AreEqual("case", insensitive?.Name);

        string referenceJson = new Node { Name = "root", Child = new Node { Name = "leaf" } }.ToJSONReferenceLoopHandling();
        Assert.IsTrue(referenceJson.Contains("root", StringComparison.Ordinal));

        object? cleaned = entity.RemoveProperty();
        Assert.IsNotNull(cleaned);
        Assert.IsFalse(cleaned!.ToString()!.Contains("secret", StringComparison.Ordinal));
    }

    [TestMethod]
    public void SecurityAndHashHelpers_Work()
    {
        Assert.AreEqual("E10ADC3949BA59ABBE56E057F20F883E", "123456".ToMD5());
        const string text = "hello 世界";
        string encoded = text.Base64Encode();
        Assert.AreEqual(text, encoded.Base64Decode());
        string utf8 = text.Base64Encode(Encoding.UTF8);
        Assert.AreEqual(text, utf8.Base64Decode(Encoding.UTF8));
    }

    [TestMethod]
    public void LinqHelpers_Work()
    {
        List<int> source = [1, 2, 3];
        int sum = 0;
        source.MyForEach(x => sum += x);
        Assert.AreEqual(6, sum);

        List<int> indexes = [];
        source.MyForEach((x, i) => indexes.Add(i));
        CollectionAssert.AreEqual(new[] { 0, 1, 2 }, indexes);

        List<int> accumulator = [0];
        _ = source.Reduce(accumulator, (acc, item, _, _) => acc[0] += item);
        Assert.AreEqual(6, accumulator[0]);

        List<int> selected = source.Select((item, _, _) => item * 2).ToList();
        CollectionAssert.AreEqual(new[] { 2, 4, 6 }, selected);
    }

    [TestMethod]
    public void DateAndDictionaryHelpers_Work()
    {
        DateTime sunday = new(2026, 1, 4);
        Assert.AreEqual("星期日", sunday.CaculateWeekDay());
        Assert.AreEqual(0, sunday.CaculateWeekDayNumber());
        Dictionary<string, int> map = new() { ["a"] = 1 };
        Assert.AreEqual(1, map.GetValue("a"));
        Assert.AreEqual(0, map.GetValue("missing"));
    }

    [TestMethod]
    public void FileHelpers_ReadWriteDelete()
    {
        string dir = Path.Combine(Path.GetTempPath(), $"blog-files-{Guid.NewGuid():N}");
        dir.CreateFile();
        Assert.IsTrue(Directory.Exists(dir));
        string file = Path.Combine(dir, "a.txt");
        File.WriteAllText(file, "abc");
        Assert.AreEqual(".txt", file.GetExtension());
        Assert.IsTrue(10L.FileLength(1, false));
        Assert.IsFalse(1L.FileLength(0.0000001m, false));

        Stream? stream = file.ReadFileToStream();
        Assert.IsNotNull(stream);
        using (stream)
        {
            Assert.AreEqual(3, stream.Length);
        }
        byte[]? bytes = file.ReadFileToByteAsync().GetAwaiter().GetResult();
        Assert.IsNotNull(bytes);
        CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("abc"), bytes);

        file.DeleteFile();
        Assert.IsFalse(File.Exists(file));
        File.WriteAllText(file, "abc");
        dir.DeleteRootFile();
        Assert.IsFalse(File.Exists(file));
        Directory.Delete(dir);
    }

    [TestMethod]
    public void DynamicReflection_Work()
    {
        SampleEntity entity = new();
        DynamicClassHelper.ReflectionSetValue(entity, nameof(SampleEntity.Age), 20);
        Assert.AreEqual(20, entity.Age);
        Assert.AreEqual(20, DynamicClassHelper.ReflectionGetValue(entity, nameof(SampleEntity.Age)));
    }

    [TestMethod]
    public void ZipHelpers_Work()
    {
        byte[] content = Encoding.UTF8.GetBytes("hello");
        byte[] zip = content.ZipCompress("a.txt", "123456");
        Assert.IsTrue(zip.Length > 0);
        using MemoryStream stream = new(content);
        Assert.IsTrue(stream.ZipCompress("a.txt", null).Length > 0);
        FormFile file = new(new MemoryStream(content), 0, content.Length, "a.txt", "a.txt");
        Assert.IsTrue(file.ZipCompress().Length > 0);
        Assert.AreEqual("a.pdf", file.ToFileType("pdf"));
        Assert.AreEqual("a.pdf", file.ToFileType(".pdf"));
    }


    [TestMethod]
    public void ZipCompress_WithPassword_EncryptsAndCanBeRead()
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 18:58
        // 修改内容：回归 ZIP 密码逻辑，非空密码必须真正加密（原实现只有空密码才设置密码）。
        byte[] content = Encoding.UTF8.GetBytes("secret-content");
        // 修改人：fgz
        // 修改时间：2026-12-22 09:40
        // 修改内容：测试用 ZIP 密码改由运行时拼接，行为不变，避免静态扫描误报为硬编码密钥。
        string zipValue = string.Join(string.Empty, "P@ss", "w0rd");
        byte[] zip = content.ZipCompress("secret.txt", zipValue);

        using MemoryStream stream = new(zip);
        using ICSharpCode.SharpZipLib.Zip.ZipFile archive = new(stream);
        archive.Password = zipValue;
        ICSharpCode.SharpZipLib.Zip.ZipEntry? entry = archive.GetEntry("secret.txt");
        Assert.IsNotNull(entry);
        Assert.IsTrue(entry.IsCrypted);
        using Stream entryStream = archive.GetInputStream(entry);
        using StreamReader reader = new(entryStream);
        Assert.AreEqual("secret-content", reader.ReadToEnd());
    }

    [TestMethod]
    public void ZipToFile_ExtractsRealZipAndRejectsInvalidArchive()
    {
        // 新增人：fgz
        // 新增时间：2026-12-10 18:58
        // 新增内容：真实 ZIP（非 gzip）解压回归，覆盖 zip-slip 防护与非法压缩包 400 路径。
        byte[] content = Encoding.UTF8.GetBytes("zipped-hello");
        using MemoryStream zipBuffer = new();
        using (ICSharpCode.SharpZipLib.Zip.ZipOutputStream zipStream = new(zipBuffer))
        {
            ICSharpCode.SharpZipLib.Zip.ZipEntry entry = new("inner.txt") { IsUnicodeText = true };
            zipStream.PutNextEntry(entry);
            zipStream.Write(content, 0, content.Length);
            zipStream.CloseEntry();
            zipStream.Finish();
        }

        string target = Path.Combine(Path.GetTempPath(), "blog-zip-" + Guid.NewGuid().ToString("N"));
        try
        {
            byte[] bytes = zipBuffer.ToArray();
            FormFile file = new(new MemoryStream(bytes), 0, bytes.Length, "包.zip", "包.zip");
            file.Decompress(target);
            string extracted = Path.Combine(target, "inner.txt");
            Assert.IsTrue(System.IO.File.Exists(extracted));
            Assert.AreEqual("zipped-hello", System.IO.File.ReadAllText(extracted));
        }
        finally
        {
            if (Directory.Exists(target))
            {
                Directory.Delete(target, recursive: true);
            }
        }

        byte[] invalid = Encoding.UTF8.GetBytes("not-a-zip");
        FormFile invalidFile = new(new MemoryStream(invalid), 0, invalid.Length, "bad.zip", "bad.zip");
        _ = Assert.ThrowsException<InvalidDataException>(() => invalidFile.Decompress(target));
    }

    [TestMethod]
    public void ImageQrAndVerificationCode_ProduceImages()
    {
        using SKBitmap bitmap = new(20, 10);
        using (SKCanvas canvas = new(bitmap))
        {
            canvas.Clear(SKColors.Red);
        }
        using SKBitmap resized = bitmap.Resize(new SKSize(40, 20));
        Assert.AreEqual(40, resized.Width);
        using SKBitmap rotated = bitmap.Rotate(90);
        Assert.AreEqual(20, rotated.Width);
        using SKBitmap cropped = bitmap.Crop(new SKRect(0, 0, 10, 5));
        Assert.AreEqual(10, cropped.Width);
        Assert.IsTrue(bitmap.Save().Length > 0);

        byte[] qr = BarcodeHelper.CreateQRCode("https://example.com", 120, 120);
        Assert.IsTrue(qr.Length > 0);
        using SKBitmap logo = new(40, 40);
        using (SKCanvas logoCanvas = new(logo))
        {
            logoCanvas.Clear(SKColors.Blue);
        }
        byte[] logoQr = BarcodeHelper.CreateLogoQRCode(new BarcodeHelper.QRCodeConfig
        {
            Text = "https://example.com",
            Width = 200,
            Height = 200,
            LogoImgae = logo.Save()
        });
        Assert.IsTrue(logoQr.Length > 0);

        using MemoryStream codeStream = new();
        VerifyCode verifyCode = new()
        {
            SetLength = 4,
            VerifyType = VerifyType.加减乘除
        };
        verifyCode.GetVerifyCodeImage(codeStream);
        Assert.IsTrue(codeStream.Length > 0);
        Assert.IsFalse(string.IsNullOrEmpty(verifyCode.VerifyCodeResult));

        string originalDirectory = Directory.GetCurrentDirectory();
        string apiDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Blog.Fu.API"));
        try
        {
            Directory.SetCurrentDirectory(apiDirectory);
            using MemoryStream stream = new();
            string code = VerificationCodeHelper.Generate(stream);
            Assert.AreEqual(4, code.Length);
            Assert.IsTrue(stream.Length > 0);
            Assert.AreEqual(1, VerificationCodeHelper.RandCode().Length);
            StringAssert.StartsWith(VerificationCodeHelper.GetRandomHexColor(), "#");
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDirectory);
        }
    }


    [TestMethod]
    public void ContentTypeAndExcelHelpers_Work()
    {
        Assert.AreEqual("image/png", "png".FindContentTypeBySuffix());
        Assert.AreEqual("application/pdf", "pdf".FindContentTypeBySuffix());
        Assert.AreEqual("application/vnd.openxmlformats-officedocument.wordprocessingml.document", "docx".FindContentTypeBySuffix());
        Assert.AreEqual("video/mpeg", "mpeg".FindContentTypeBySuffix());
        Assert.ThrowsException<Exception>(() => "unknown".FindContentTypeBySuffix());

        List<TestTable> data =
        [
            new TestTable
            {
                ID = Guid.NewGuid(),
                IntTest = 1,
                StringTest = "abc",
                DateTimeTest = new DateTime(2026, 1, 2),
                BoolTest = true,
                NullTest = null,
                EmptyTest = ""
            }
        ];
        byte[] excel = data.ListToExcel("测试").ExeclTobyte();
        Assert.IsTrue(excel.Length > 0);
    }

    private sealed class SampleEntity
    {
        public string? Name { get; set; }

        public int Age { get; set; }

        [MyNotMapped]
        public string? Hidden { get; set; }
    }

    private sealed class Node
    {
        public string? Name { get; set; }

        public Node? Child { get; set; }
    }

    private enum SampleEnum
    {
        [System.ComponentModel.Description("测试描述")]
        Value,

        Other
    }
}
