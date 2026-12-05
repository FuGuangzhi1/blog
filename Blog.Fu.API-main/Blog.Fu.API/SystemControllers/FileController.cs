using Blog.Fu.Common.Helper.File;
using Blog.Fu.Common.Helper.Number;
using Blog.Fu.Common.Helper.PDF;
using Blog.Fu.Common.Helper.Picture;
using Microsoft.AspNetCore.Http.HttpResults;

// 新增人：fgz 新增时间：2026-12-05 10:50
// 新增内容：小工具需要的 PDF/Word 转换别名，避免 PdfSharp 与 Spire 类型重名。
using PdfSharpDocument = PdfSharp.Pdf.PdfDocument;
using PdfSharpOpenMode = PdfSharp.Pdf.IO.PdfDocumentOpenMode;
using PdfSharpReader = PdfSharp.Pdf.IO.PdfReader;

namespace Blog.Fu.API.SystemControllers;
/// <summary>
/// 文件操作
/// </summary>
/// <remarks>
/// 
/// </remarks>
/// <param name="hostingEnvironment"></param>
public sealed class FileController(IWebHostEnvironment hostingEnvironment) : IAutoApi
{

    /// <summary>
    /// Create wwwroot need files
    /// </summary>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：目录初始化属于运维操作，限制为管理员（主角），避免任意登录用户修改服务器目录。
    [Role("主角")]
    public IActionResult InitWwwrootFile()
    {
        string[] filesPath = ["/video", "/file", "/file/newFile", "/file/temp", "/file/useless"];
        filesPath.MyForEach(path => (hostingEnvironment.WebRootPath + path).CreateFile());
        return Succee(message: "文件夹创建成功");
    }
    /// <summary>
    ///  Delete wwwroot no need files
    /// </summary>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：删除上传目录是破坏性操作，限制为管理员（主角），避免普通登录用户清空文件。
    [Role("主角")]
    public IActionResult DeleteFile()
    {
        string[] filesPath = ["file/newFile", "file/useless"];
        // 修改人：fgz
        // 修改时间：2026-12-03 18:04
        // 修改内容：原来用 hostingEnvironment + path 做字符串拼接，IWebHostEnvironment 会被 ToString 成类型名，
        //           实际删的是 "Microsoft.AspNetCore.Hosting.HostingEnvironment/file/..." 这种垃圾目录；改为 WebRootPath + Path.Combine。
        filesPath.MyForEach(path => Path.Combine(hostingEnvironment.WebRootPath, path).DeleteRootFile());

        return Succee(message: "文件夹删除成功");
    }
    /// <summary>
    /// Add Img Watermark 图片加水印
    /// </summary>
    /// <param name="file"></param>
    /// <param name="watermarkText"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：小工具面向博客访客开放，按 IP 限流并限制文件大小。
    [Anonymity]
    [Throttle(5, 10)]
    [FileSize(10)]
    [FileFormat("png, jpeg,jpg")]
    public IActionResult AddImgWatermark(IFormFile file, string watermarkText = "小付同学", float x = 10, float y = 10)
    {
        return file.FileToBytes().AddWatermark(watermarkText, x, y).FileSuccee(suffixContentType: "jpg", enableRangeProcessing: true, fileDownloadName: file.FileName);
    }

    /// <summary>
    /// Recognizing text in images 识别图片文字
    /// </summary>
    /// <param name="file"></param>
    /// <param name="isChinese"></param>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-05 15:38
    // 修改内容：OCR 会消耗较多 CPU，补 10MB 大小限制，避免超大图片占用处理线程。
    [FileSize(10)]
    [FileFormat("png,jpeg,jpg")]
    public IActionResult RecognizTextImg(IFormFile file, bool isChinese = true)
    {
        return Succee(file.FileToBytes().RecognizingTextImg(isChinese ? "chi_sim" : "eng"));
    }

    /// <summary>
    /// Compress image 图片压缩
    /// </summary>
    /// <param name="file"></param>
    /// <param name="quality"></param>
    /// <returns></returns>
    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：图片压缩开放给访客使用，限制 10MB、每 IP 5 次/10 秒。
    [Anonymity]
    [Throttle(5, 10)]
    [FileSize(10)]
    [FileFormat("png,jpeg,jpg")]
    public IActionResult CompressImage(IFormFile file, int quality = 70)
    {
        return FileSuccee(file.FileToBytes().CompressImage(quality),
                "jpeg",
                file.ToFileType("jpeg"));
    }

    /// <summary>
    /// xls or xlsx file stream to PDF
    /// </summary>
    /// <returns></returns>
    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：Excel 转 PDF 开放给访客使用，限制 20MB、每 IP 5 次/10 秒。
    [Anonymity]
    [Throttle(5, 10)]
    [FileSize(20)]
    [FileFormat("xls,xlsx")]
    public IActionResult ExcelToPDF(IFormFile file)
    {
        return file.OpenReadStream().ExcelToPDF().FileSuccee("pdf", file.ToFileType("pdf"));
    }

    /// <summary>
    /// 文件压缩成zip
    /// </summary>
    /// <param name="file"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-05 15:38
    // 修改内容：补 20MB 大小限制，避免压缩超大文件导致内存与磁盘压力。
    [FileSize(20)]
    public IActionResult FileToZip(IFormFile file, string? password)
    {
        return file.ZipCompress(password).FileSuccee("zip", file.ToFileType("zip"));
    }
    /// <summary>
    /// 文件解压zip
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-05 15:38
    // 修改内容：补 20MB 大小限制，防止 zip 炸弹/超大压缩包解压占满磁盘。
    [FileSize(20)]
    [FileFormat("zip")]
    public IActionResult ZipToFile(IFormFile file)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 18:05
        // 修改内容：同上，修正路径拼接方式，并捕获非法文件名返回 400 而不是 500。
        string basePath = Path.Combine(hostingEnvironment.WebRootPath, "file", "temp");
        try
        {
            file.Decompress(basePath);
        }
        catch (InvalidDataException ex)
        {
            return Error(message: ex.Message, state: 400);
        }
        return Succee(basePath);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：PDF 转 Excel 开放给访客使用，限制 20MB、每 IP 5 次/10 秒。
    [Anonymity]
    [Throttle(5, 10)]
    [FileSize(20)]
    [FileFormat("pdf")]
    public IActionResult PDFToExcel(IFormFile file)
    {
        byte[] xlsx = OfficeConvertHelper.RemoveSpireWatermarkFromXlsx(
            file.OpenReadStream().PDFToExcel());
        return xlsx.FileSuccee("xlsx", file.ToFileType("xlsx"));
    }

    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：PDF 合并。使用 PdfSharp 的 Import 模式逐页复制，文件总大小限制 60MB。
    /// <summary>
    /// 合并多个 PDF
    /// </summary>
    /// <param name="files">至少两个 PDF 文件</param>
    /// <returns></returns>
    [Anonymity]
    [Throttle(3, 10)]
    public IActionResult MergePdf([FromForm] IFormFile[] files)
    {
        if (files is null || files.Length < 2)
        {
            return Error(message: "请至少上传两个 PDF 文件", state: 400);
        }
        if (files.Any(x => x.Length <= 0 || x.Length > 20 * 1024 * 1024))
        {
            return Error(message: "单个 PDF 大小需在 20MB 以内", state: 400);
        }
        if (files.Sum(x => x.Length) > 60 * 1024 * 1024)
        {
            return Error(message: "PDF 总大小不能超过 60MB", state: 400);
        }

        try
        {
            using PdfSharpDocument output = new();
            foreach (IFormFile file in files)
            {
                using Stream input = file.OpenReadStream();
                using PdfSharpDocument document = PdfSharpReader.Open(input, PdfSharpOpenMode.Import);
                for (int i = 0; i < document.PageCount; i++)
                {
                    _ = output.AddPage(document.Pages[i]);
                }
            }

            using MemoryStream result = new();
            output.Save(result);
            return result.ToArray().FileSuccee("pdf", "合并文件.pdf");
        }
        catch (Exception ex)
        {
            return Error(message: $"PDF 合并失败：{ex.Message}", state: 400);
        }
    }

    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：PDF 转 Word。使用 Spire.Pdf 的 DOCX 导出能力。
    /// <summary>
    /// PDF 转 Word
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [Anonymity]
    [Throttle(3, 10)]
    [FileSize(20)]
    [FileFormat("pdf")]
    public IActionResult PdfToWord(IFormFile file)
    {
        try
        {
            using Stream input = file.OpenReadStream();
            return OfficeConvertHelper.PdfToWord(input).FileSuccee("docx", file.ToFileType("docx"));
        }
        catch (Exception ex)
        {
            return Error(message: $"PDF 转 Word 失败：{ex.Message}", state: 400);
        }
    }

    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：Excel 转 Word。先由 Spire.Xls 转 PDF，再走 PDF 转 DOCX，避免 Word 组件水印。
    /// <summary>
    /// Excel 转 Word
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [Anonymity]
    [Throttle(3, 10)]
    [FileSize(20)]
    [FileFormat("xls,xlsx")]
    public IActionResult ExcelToWord(IFormFile file)
    {
        try
        {
            using Stream input = file.OpenReadStream();
            return OfficeConvertHelper.ExcelToWord(input).FileSuccee("docx", file.ToFileType("docx"));
        }
        catch (Exception ex)
        {
            return Error(message: $"Excel 转 Word 失败：{ex.Message}", state: 400);
        }
    }

    /// <summary>
    /// 文件转base64
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-05 15:38
    // 修改内容：Base64 编码会把文件放大 1/3，补 10MB 限制，避免响应体过大。
    [FileSize(10)]
    public string? FileToBase64(IFormFile file)
    {
        return file.OpenReadStream().ToBase64();
    }

    /// <summary>
    /// base64转图片
    /// </summary>
    /// <param name="fileString"></param>
    /// <returns></returns>
    public IActionResult? Base64ToFile(FileString fileString)
    {
        return fileString.Base64String.ToFile()?.StreamToBytes().CompressImage(70)?.FileSuccee("png", "图片.png");
    }

    /// <summary>
    /// 获取一张帅哥图片
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public IActionResult? GetHandsomeBoy()
    {
        string[] base64Array = ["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"];
        return base64Array[NumberHelper.GetInt(0, base64Array.Length - 1)]
            .ToFile()?.StreamToBytes().CompressImage(70).FileSuccee("png", "帅哥.png");
    }
    /// <summary>
    /// 文件下载
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    [HttpGet]
    [Anonymity]
    [TypeFilter(typeof(CurrentLimitingAttribute))]
    [Throttle(5, 5)]
    public IActionResult FileDownload(string key)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 18:11
        // 修改内容：key 被直接拼进 "\video\{key}.zip"，传入 ..\ 可读取任意 zip；改为只接受不含路径分隔符的文件名。
        if (key != Path.GetFileName(key) || key.Contains("..", StringComparison.Ordinal))
        {
            return Error(message: "非法的密钥", state: 400);
        }

        string videoRoot = Path.Combine(hostingEnvironment.WebRootPath, "video");
        if (key.Equals("我喜熊"))
        {
            string url = Path.Combine(videoRoot, "熊熊.zip");
            return url.ReadFileToStream()?.FileSuccee("zip", "熊熊.zip", true) ?? Warning("密钥没有对应视频");
        }
        else
        {
            string url = Path.Combine(videoRoot, $"{key}.zip");
            return url.ReadFileToStream()?.FileSuccee("zip", $"{key}.zip", true) ?? Warning("密钥没有对应视频");
        }
    }

    /// <summary>
    /// pdf水印（待完善）
    /// </summary>
    /// <param name="file"></param>
    /// <param name="img"></param>
    /// <param name="watermarkText"></param>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-05 15:38
    // 修改内容：废弃端点也补大小限制，避免被遗忘后被匿名大文件请求利用。
    [Anonymity]
    [Obsolete]
    [FileSize(20)]
    public IActionResult AddPDFWatermark(IFormFile file, IFormFile img, string watermarkText)
    {
        return file.OpenReadStream()
              .AddPDFWatermark(new WatermarkOptions
              {
                  ImageBytes = img.OpenReadStream(),
                  WatermarkCount = 3,
                  WatermarkText = watermarkText,
                  Opacity = 0.5,
                  Width = 100,
                  Height = 50,
                  HorizontalSpacing = 20,
                  VerticalSpacing = 20
              })
              .FileSuccee("pdf", file.FileName);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="pageContents"></param>
    /// <returns></returns>
    [Anonymity]
    public IActionResult CreatePdf(PdfPageContent[] pageContents)
    {
        return PDFSharpHelper.CreatePdf(pageContents).FileSuccee("pdf", "测试.pdf");
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Base64String"></param>
    public record FileString(string Base64String);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：图片转 ICO 开放给访客使用，增加限流与大小限制。
    [Anonymity]
    [Throttle(5, 10)]
    [FileSize(10)]
    [FileFormat("png,jpeg,jpg")]
    public IActionResult ConvertToIcon(IFormFile file)
    {
        return file.OpenReadStream().ConvertToFormat(ImageMagickExtensions.ImageMagickImageFormat.ICO, 64, 64).FileSuccee("ico", file.ToFileType("ico"));
    }

}
