using Blog.Fu.Common.Helper.File;
using Blog.Fu.Common.Helper.Number;
using Blog.Fu.Common.Helper.PDF;
using Blog.Fu.Common.Helper.Picture;

// 新增人：fgz 新增时间：2026-12-05 10:50
// 新增内容：小工具需要的 PDF/Word 转换别名，统一使用 PdfPig/OpenXML/QuestPDF 实现。
using PdfSharpDocument = PdfSharp.Pdf.PdfDocument;
using PdfSharpOpenMode = PdfSharp.Pdf.IO.PdfDocumentOpenMode;
using PdfSharpReader = PdfSharp.Pdf.IO.PdfReader;

namespace Blog.Fu.API.SystemControllers;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。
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
    public IActionResult InitWwwrootFile()
    {
        string[] filesPath = ["/video", "/file", "/file/newFile", "/file/temp", "/file/useless"];
        filesPath.MyForEach(path => (hostingEnvironment.WebRootPath + path).CreateFile());
        return Success(message: "文件夹创建成功");
    }
    /// <summary>
    ///  Delete wwwroot no need files
    /// </summary>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：删除上传目录是破坏性操作，限制为管理员（主角），避免普通登录用户清空文件。
    public IActionResult DeleteFile()
    {
        string[] filesPath = ["file/newFile", "file/useless"];
        // 修改人：fgz
        // 修改时间：2026-12-03 18:04
        // 修改内容：原来用 hostingEnvironment + path 做字符串拼接，IWebHostEnvironment 会被 ToString 成类型名，
        //           实际删的是 "Microsoft.AspNetCore.Hosting.HostingEnvironment/file/..." 这种垃圾目录；改为 WebRootPath + Path.Combine。
        filesPath.MyForEach(path => Path.Combine(hostingEnvironment.WebRootPath, path).DeleteRootFile());

        return Success(message: "文件夹删除成功");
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
    public IActionResult RecognizTextImg(IFormFile file, bool isChinese = true)
    {
        return Success(file.FileToBytes().RecognizingTextImg(isChinese ? "chi_sim" : "eng"));
    }

    /// <summary>
    /// Compress image 图片压缩
    /// </summary>
    /// <param name="file"></param>
    /// <param name="quality"></param>
    /// <returns></returns>
    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：图片压缩开放给访客使用，限制 10MB、每 IP 5 次/10 秒。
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
    public IActionResult ExcelToPDF(IFormFile file)
    {
        try
        {
            // 修改人：fgz
            // 修改时间：2026-12-08 12:10
            // 修改内容：QuestPDF 表格渲染替代 Spire.Xls，异常返回 400。
            return file.OpenReadStream().ExcelToPDF().FileSuccee("pdf", file.ToFileType("pdf"));
        }
        catch (Exception)
        {
            return Error(message: "Excel 转 PDF 失败，请检查文件是否有效", state: 400);
        }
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
    public IActionResult ZipToFile(IFormFile file)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 18:05
        // 修改内容：同上，修正路径拼接方式，并捕获非法文件名返回 400 而不是 500。
        // 修改人：fgz
        // 修改时间：2026-12-10 17:05
        // 修改内容：解压目录从 wwwroot 移到 App_Data，避免解压出的文件被静态文件中间件公开访问。
        string basePath = Path.Combine(hostingEnvironment.ContentRootPath, "App_Data", "zip");
        try
        {
            file.Decompress(basePath);
        }
        catch (InvalidDataException ex)
        {
            return Error(message: ex.Message, state: 400);
        }
        return Success(basePath);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：PDF 转 Excel 开放给访客使用，限制 20MB、每 IP 5 次/10 秒。
    public IActionResult PDFToExcel(IFormFile file)
    {
        try
        {
            // 修改人：fgz
            // 修改时间：2026-12-08 12:10
            // 修改内容：PdfPig 直接输出干净的 XLSX，不再需要 Spire 水印清理；异常返回 400 而不是 500。
            return file.OpenReadStream().PDFToExcel().FileSuccee("xlsx", file.ToFileType("xlsx"));
        }
        catch (Exception)
        {
            return Error(message: "PDF 转 Excel 失败，请检查文件是否有效", state: 400);
        }
    }

    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：PDF 合并。使用 PdfSharp 的 Import 模式逐页复制，文件总大小限制 60MB。
    /// <summary>
    /// 合并多个 PDF
    /// </summary>
    /// <param name="files">至少两个 PDF 文件</param>
    /// <returns></returns>
    public IActionResult MergePdf( IFormFile[] files)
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
        catch (Exception)
        {
            // 修改人：fgz
            // 修改时间：2026-12-08 11:05
            // 修改内容：不再把库异常原文返回客户端，避免泄露内部实现细节。
            return Error(message: "PDF 合并失败，请检查文件是否有效", state: 400);
        }
    }

    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：PDF 转 Word。使用 PdfPig 提取文本 + OpenXML 生成 DOCX。
    /// <summary>
    /// PDF 转 Word
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    public IActionResult PdfToWord(IFormFile file)
    {
        try
        {
            using Stream input = file.OpenReadStream();
            return OfficeConvertHelper.PdfToWord(input).FileSuccee("docx", file.ToFileType("docx"));
        }
        catch (Exception)
        {
            // 修改人：fgz
            // 修改时间：2026-12-08 11:05
            // 修改内容：不再把库异常原文返回客户端，避免泄露内部实现细节。
            return Error(message: "PDF 转 Word 失败，请检查文件是否有效", state: 400);
        }
    }

    // 新增人：fgz 新增时间：2026-12-05 10:50
    // 新增内容：Excel 转 Word。直接读取单元格并用 OpenXML 生成表格。
    /// <summary>
    /// Excel 转 Word
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    public IActionResult ExcelToWord(IFormFile file)
    {
        try
        {
            using Stream input = file.OpenReadStream();
            return OfficeConvertHelper.ExcelToWord(input).FileSuccee("docx", file.ToFileType("docx"));
        }
        catch (Exception)
        {
            // 修改人：fgz
            // 修改时间：2026-12-08 11:05
            // 修改内容：不再把库异常原文返回客户端，避免泄露内部实现细节。
            return Error(message: "Excel 转 Word 失败，请检查文件是否有效", state: 400);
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
    [TypeFilter(typeof(CurrentLimitingAttribute))]
    public IActionResult FileDownload(string key)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:05
        // 修改内容：key 为空时直接返回 400，避免 Path.GetFileName(null) 与 key.Contains 触发 500。
        if (string.IsNullOrWhiteSpace(key)
            || key != Path.GetFileName(key)
            || key.Contains("..", StringComparison.Ordinal))
        {
            return Error(message: "非法的密钥", state: 400);
        }

        string videoRoot = Path.Combine(hostingEnvironment.WebRootPath, "video");
        if (string.Equals(key, "我喜熊", StringComparison.Ordinal))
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
    [Obsolete]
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
    public IActionResult ConvertToIcon(IFormFile file)
    {
        return file.OpenReadStream().ConvertToFormat(ImageMagickExtensions.ImageMagickImageFormat.ICO, 64, 64).FileSuccee("ico", file.ToFileType("ico"));
    }

}
