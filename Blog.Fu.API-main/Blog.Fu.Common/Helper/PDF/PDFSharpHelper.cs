using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

using Tesseract;

namespace Blog.Fu.Common.Helper.PDF;
public class CustomFontResolver : IFontResolver
{
    public byte[]? GetFont(string faceName = "SIMKAI")
    {
        string? fontFilePath = GetFontFilePath(faceName);
        return !string.IsNullOrEmpty(fontFilePath) ? System.IO.File.ReadAllBytes(fontFilePath) : null;
    }

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        return new FontResolverInfo("SIMKAI");
    }
    private string? GetFontFilePath(string fontName)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 23:05
        // 修改内容：Linux 区分大小写，仓库字体是 SIMKAI.TTF；先按 .TTF/.ttf 查找，
        //           再按文件名忽略大小写匹配，避免 CI 上取不到字体导致 PDF 生成 NRE。
        string fontDirectory = Path.Combine(".", "wwwroot", "fonts");
        if (!Directory.Exists(fontDirectory))
        {
            fontDirectory = Path.Combine(AppContext.BaseDirectory, "wwwroot", "fonts");
        }
        string[] candidates =
        [
            Path.Combine(fontDirectory, $"{fontName}.TTF"),
            Path.Combine(fontDirectory, $"{fontName}.ttf")
        ];
        foreach (string candidate in candidates)
        {
            if (System.IO.File.Exists(candidate))
            {
                return candidate;
            }
        }

        if (!Directory.Exists(fontDirectory))
        {
            return null;
        }

        return Directory.EnumerateFiles(fontDirectory)
            .FirstOrDefault(path => string.Equals(
                Path.GetFileNameWithoutExtension(path),
                fontName,
                StringComparison.OrdinalIgnoreCase));
    }
}
public class WatermarkOptions
{
    public Stream? ImageBytes { get; set; } = null;
    public int WatermarkCount { get; set; }
    public string? WatermarkText { get; set; }
    public double Opacity { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double HorizontalSpacing { get; set; }
    public double VerticalSpacing { get; set; }
}

public static class PDFSharpHelper
{
    static PDFSharpHelper()
    {
        GlobalFontSettings.FontResolver = new CustomFontResolver();
    }
    [Obsolete]
    public static byte[] AddPDFWatermark(this Stream inputPdfBytes, WatermarkOptions options)
    {
        // 打开现有的只读PDF文档
        PdfDocument inputDocument = PdfReader.Open(inputPdfBytes, PdfDocumentOpenMode.Import);

        // 创建一个新的PDF文档用于存储添加水印后的内容
        PdfDocument outputDocument = new();

        for (int pageIndex = 0; pageIndex < inputDocument.PageCount; pageIndex++)
        {
            // 复制输入文档的页面到输出文档
            PdfPage inputPage = inputDocument.Pages[pageIndex];
            PdfPage outputPage = outputDocument.AddPage(inputPage);

            // 创建XGraphics对象用于在页面上绘制水印
            XGraphics gfx = XGraphics.FromPdfPage(outputPage);

            // 在页面上绘制每个水印
            for (int i = 0; i < options.WatermarkCount; i++)
            {
                // 计算水印位置
                double x = i * (options.Width + options.HorizontalSpacing);
                double y = i * (options.Height + options.VerticalSpacing);

                // 绘制水印图片
                if (options.ImageBytes != null)
                {
                    XImage watermarkImage = XImage.FromStream(options.ImageBytes);
                    gfx.DrawImage(watermarkImage, x, y, outputPage.Width, outputPage.Height);
                }

                // 绘制水印文字
                if (!string.IsNullOrEmpty(options.WatermarkText))
                {
                    // 创建XFont对象并设置透明度
                    XFont font = new("SIMKAI", 12);
                 
                    XBrush brush = new XSolidBrush(XColor.FromArgb((int)(options.Opacity * 255)));

                    gfx.RotateAtTransform(40, new XPoint(x, y));
                    gfx.DrawString(options.WatermarkText, font, brush, x, y);
                }
            }
        }

        using MemoryStream outputPdfStream = new();
        outputDocument.Save(outputPdfStream);
        return outputPdfStream.ToArray();
    }
    [Obsolete]
    public static byte[] AddPDFWatermark(this byte[] inputPdfBytes, WatermarkOptions options)
    {
        using MemoryStream inputPdfStream = new(inputPdfBytes);
        return inputPdfStream.AddPDFWatermark(options);
    }
    public static byte[] CreatePdf(string title = "测试", string content = "我是帅哥")
    {
        PdfDocument document = new();
        PdfPage page = document.AddPage();

        XGraphics gfx = XGraphics.FromPdfPage(page);
        XFont titleFont = new("SIMKAI", 16);
        XFont contentFont = new("SIMKAI", 12);

        XRect titleRect = new(40, 40, page.Width.Point - 80, 40);
        XRect contentRect = new(40, 100, page.Width.Point - 80, page.Height.Point - 140);


        gfx.DrawString(title, titleFont, XBrushes.Black, titleRect, XStringFormats.TopLeft);
        gfx.DrawString(content, contentFont, XBrushes.Black, contentRect, XStringFormats.TopLeft);

        using MemoryStream stream = new();
        document.Save(stream);
        return stream.ToArray();
    }
    public static byte[] CreatePdf(PdfPageContent[] pageContents)
    {
        PdfDocument document = new();

        foreach (PdfPageContent pageContent in pageContents)
        {
            PdfPage page = document.AddPage();

            XGraphics gfx = XGraphics.FromPdfPage(page);
            XFont titleFont = new("SIMKAI", 16);
            XFont contentFont = new("SIMKAI", 12);

            XRect titleRect = new(40, 40, page.Width.Point - 80, 40);
            XRect contentRect = new(40, 100, page.Width.Point - 80, page.Height.Point - 140);

            gfx.DrawString(pageContent.Title, titleFont, XBrushes.Black, titleRect, XStringFormats.TopLeft);
            gfx.DrawString(pageContent.Content, contentFont, XBrushes.Black, contentRect, XStringFormats.TopLeft);
        }

        using MemoryStream stream = new();
        document.Save(stream);
        return stream.ToArray();
    }
    public static byte[] EncryptPDF(this byte[] inputPdfBytes, string userPassword, string ownerPassword)
    {
        using MemoryStream inputPdfStream = new(inputPdfBytes);
        MemoryStream outputPdfStream = new();

        using PdfDocument document = PdfReader.Open(inputPdfStream, PdfDocumentOpenMode.Import);

        document.SecuritySettings.UserPassword = userPassword;
        document.SecuritySettings.OwnerPassword = ownerPassword;
        document.SecuritySettings.PermitAnnotations = false;
        document.SecuritySettings.PermitAssembleDocument = false;
        document.SecuritySettings.PermitExtractContent = false;
        document.SecuritySettings.PermitFormsFill = false;
        document.SecuritySettings.PermitFullQualityPrint = false;
        document.SecuritySettings.PermitModifyDocument = false;
        document.SecuritySettings.PermitPrint = false;

        document.Save(outputPdfStream);


        return outputPdfStream.ToArray();
    }
}
public class PdfPageContent
{
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
}
