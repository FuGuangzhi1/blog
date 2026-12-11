using Blog.Fu.Common.Helper.PDF;
using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/file")]
public sealed class FileApiController(FileController service) : ControllerBase
{
/// <summary>
/// 初始化Wwwroot文件
/// </summary>
[Role("主角")]
[HttpPost("initWwwrootFile")]
public IActionResult InitWwwrootFile() => service.InitWwwrootFile();

/// <summary>
/// 删除文件
/// </summary>
[Role("主角")]
[HttpDelete("deleteFile")]
public IActionResult DeleteFile() => service.DeleteFile();

/// <summary>
/// 图片加水印
/// </summary>
[Anonymity]
[Throttle(5, 10)]
[FileSize(10)]
[FileFormat("png, jpeg,jpg")]
[HttpPost("addImgWatermark")]
public IActionResult AddImgWatermark(IFormFile file, string watermarkText = "小付同学", float x = 10, float y = 10) => service.AddImgWatermark(file, watermarkText, x, y);

/// <summary>
/// 图片文字识别
/// </summary>
[FileSize(10)]
[FileFormat("png,jpeg,jpg")]
[HttpPost("recognizTextImg")]
public IActionResult RecognizTextImg(IFormFile file, bool isChinese = true) => service.RecognizTextImg(file, isChinese);

/// <summary>
/// 压缩图片
/// </summary>
[Anonymity]
[Throttle(5, 10)]
[FileSize(10)]
[FileFormat("png,jpeg,jpg")]
[HttpPost("compressImage")]
public IActionResult CompressImage(IFormFile file, int quality = 70) => service.CompressImage(file, quality);

/// <summary>
/// Excel 转 PDF
/// </summary>
[Anonymity]
[Throttle(5, 10)]
[FileSize(20)]
[FileFormat("xls,xlsx")]
[HttpPost("excelToPDF")]
public IActionResult ExcelToPDF(IFormFile file) => service.ExcelToPDF(file);

/// <summary>
/// 文件转Zip
/// </summary>
[FileSize(20)]
[HttpPost("fileToZip")]
public IActionResult FileToZip(IFormFile file, string? password) => service.FileToZip(file, password);

/// <summary>
/// Zip转文件
/// </summary>
[FileSize(20)]
[FileFormat("zip")]
[HttpPost("zipToFile")]
public IActionResult ZipToFile(IFormFile file) => service.ZipToFile(file);

/// <summary>
/// PDF 转 Excel
/// </summary>
[Anonymity]
[Throttle(5, 10)]
[FileSize(20)]
[FileFormat("pdf")]
[HttpPost("pdfToExcel")]
public IActionResult PDFToExcel(IFormFile file) => service.PDFToExcel(file);

/// <summary>
/// 合并 PDF
/// </summary>
[Anonymity]
[Throttle(3, 10)]
[HttpPost("mergePdf")]
public IActionResult MergePdf( IFormFile[] files) => service.MergePdf(files);

/// <summary>
/// PDF 转 Word
/// </summary>
[Anonymity]
[Throttle(3, 10)]
[FileSize(20)]
[FileFormat("pdf")]
[HttpPost("pdfToWord")]
public IActionResult PdfToWord(IFormFile file) => service.PdfToWord(file);

/// <summary>
/// Excel 转 Word
/// </summary>
[Anonymity]
[Throttle(3, 10)]
[FileSize(20)]
[FileFormat("xls,xlsx")]
[HttpPost("excelToWord")]
public IActionResult ExcelToWord(IFormFile file) => service.ExcelToWord(file);

/// <summary>
/// 文件转基础64
/// </summary>
[FileSize(10)]
[HttpPost("fileToBase64")]
public string? FileToBase64(IFormFile file) => service.FileToBase64(file);

/// <summary>
/// 基础64转文件
/// </summary>
[HttpPost("base64ToFile")]
public IActionResult? Base64ToFile([FromBody]FileController.FileString fileString) => service.Base64ToFile(fileString);

/// <summary>
/// 文件下载
/// </summary>
[Anonymity]
[Throttle(5, 5)]
[HttpGet("fileDownload")]
public IActionResult FileDownload(string key) => service.FileDownload(key);

/// <summary>
/// PDF 加水印
/// </summary>
[Anonymity]
[Obsolete]
[FileSize(20)]
[HttpPost("addPDFWatermark")]
public IActionResult AddPDFWatermark(IFormFile file, IFormFile img, string watermarkText) => service.AddPDFWatermark(file, img, watermarkText);

/// <summary>
/// 生成 PDF
/// </summary>
[Anonymity]
[HttpPost("createPdf")]
public IActionResult CreatePdf([FromBody]PdfPageContent[] pageContents) => service.CreatePdf(pageContents);

/// <summary>
/// 图片转 ICO
/// </summary>
[Anonymity]
[Throttle(5, 10)]
[FileSize(10)]
[FileFormat("png,jpeg,jpg")]
[HttpPost("convertToIcon")]
public IActionResult ConvertToIcon(IFormFile file) => service.ConvertToIcon(file);

}
