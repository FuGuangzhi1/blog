using Blog.Fu.Common.Helper.PDF;
using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/file")]
public sealed class FileApiController(FileController service) : ControllerBase
{
[Role("主角")]
[HttpPost("initWwwrootFile")]
public IActionResult InitWwwrootFile() => service.InitWwwrootFile();

[Role("主角")]
[HttpDelete("deleteFile")]
public IActionResult DeleteFile() => service.DeleteFile();

[Anonymity]
[Throttle(5, 10)]
[FileSize(10)]
[FileFormat("png, jpeg,jpg")]
[HttpPost("addImgWatermark")]
public IActionResult AddImgWatermark(IFormFile file, string watermarkText = "小付同学", float x = 10, float y = 10) => service.AddImgWatermark(file, watermarkText, x, y);

[FileSize(10)]
[FileFormat("png,jpeg,jpg")]
[HttpPost("recognizTextImg")]
public IActionResult RecognizTextImg(IFormFile file, bool isChinese = true) => service.RecognizTextImg(file, isChinese);

[Anonymity]
[Throttle(5, 10)]
[FileSize(10)]
[FileFormat("png,jpeg,jpg")]
[HttpPost("compressImage")]
public IActionResult CompressImage(IFormFile file, int quality = 70) => service.CompressImage(file, quality);

[Anonymity]
[Throttle(5, 10)]
[FileSize(20)]
[FileFormat("xls,xlsx")]
[HttpPost("excelToPDF")]
public IActionResult ExcelToPDF(IFormFile file) => service.ExcelToPDF(file);

[FileSize(20)]
[HttpPost("fileToZip")]
public IActionResult FileToZip(IFormFile file, string? password) => service.FileToZip(file, password);

[FileSize(20)]
[FileFormat("zip")]
[HttpPost("zipToFile")]
public IActionResult ZipToFile(IFormFile file) => service.ZipToFile(file);

[Anonymity]
[Throttle(5, 10)]
[FileSize(20)]
[FileFormat("pdf")]
[HttpPost("pDFToExcel")]
public IActionResult PDFToExcel(IFormFile file) => service.PDFToExcel(file);

[Anonymity]
[Throttle(3, 10)]
[HttpPost("mergePdf")]
public IActionResult MergePdf( IFormFile[] files) => service.MergePdf(files);

[Anonymity]
[Throttle(3, 10)]
[FileSize(20)]
[FileFormat("pdf")]
[HttpPost("pdfToWord")]
public IActionResult PdfToWord(IFormFile file) => service.PdfToWord(file);

[Anonymity]
[Throttle(3, 10)]
[FileSize(20)]
[FileFormat("xls,xlsx")]
[HttpPost("excelToWord")]
public IActionResult ExcelToWord(IFormFile file) => service.ExcelToWord(file);

[FileSize(10)]
[HttpPost("fileToBase64")]
public string? FileToBase64(IFormFile file) => service.FileToBase64(file);

[HttpPost("base64ToFile")]
public IActionResult? Base64ToFile([FromBody]FileController.FileString fileString) => service.Base64ToFile(fileString);

[Anonymity]
[HttpGet("getHandsomeBoy")]
public IActionResult? GetHandsomeBoy() => service.GetHandsomeBoy();

[Anonymity]
[TypeFilter(typeof(CurrentLimitingAttribute))]
[Throttle(5, 5)]
[HttpGet("fileDownload")]
public IActionResult FileDownload(string key) => service.FileDownload(key);

[Anonymity]
[Obsolete]
[FileSize(20)]
[HttpPost("addPDFWatermark")]
public IActionResult AddPDFWatermark(IFormFile file, IFormFile img, string watermarkText) => service.AddPDFWatermark(file, img, watermarkText);

[Anonymity]
[HttpPost("createPdf")]
public IActionResult CreatePdf([FromBody]PdfPageContent[] pageContents) => service.CreatePdf(pageContents);

[Anonymity]
[Throttle(5, 10)]
[FileSize(10)]
[FileFormat("png,jpeg,jpg")]
[HttpPost("convertToIcon")]
public IActionResult ConvertToIcon(IFormFile file) => service.ConvertToIcon(file);

}