using System.Globalization;

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using NPOI.SS.UserModel;

using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

using W = DocumentFormat.OpenXml.Wordprocessing;

namespace Blog.Fu.API.Services.Tool;

// 新增人：fgz
// 新增时间：2026-12-05 11:10
// 新增内容：不依赖商业 Word/PDF 组件的轻量转换：
//           1) 用 PdfPig 提取 PDF 文本，再用 OpenXML 生成 DOCX；
//           2) Excel 读取单元格后生成带表格的 DOCX。
// 修改人：fgz
// 修改时间：2026-12-08 12:10
// 修改内容：移除 Spire.Pdf 文本提取与水印清理逻辑，改用 Apache-2.0 的 PdfPig。
/// <summary>
/// Office 文档转换辅助
/// </summary>
public static class OfficeConvertHelper
{
    /// <summary>
    /// PDF 转 Word（按页提取文本，保留段落换行）
    /// </summary>
    /// <param name="pdfStream">PDF 流</param>
    /// <returns>DOCX 字节</returns>
    public static byte[] PdfToWord(Stream pdfStream)
    {
        pdfStream.Position = 0;
        using PdfDocument document = PdfDocument.Open(pdfStream);
        StringBuilder text = new();
        foreach (Page page in document.GetPages())
        {
            text.AppendLine(page.Text);
            text.AppendLine();
        }

        string[] lines = text.ToString()
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n')
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToArray();
        return BuildDocxFromLines(lines);
    }

    /// <summary>
    /// Excel 转 Word（每个工作表生成标题 + 表格）
    /// </summary>
    /// <param name="excelStream">Excel 流</param>
    /// <returns>DOCX 字节</returns>
    public static byte[] ExcelToWord(Stream excelStream)
    {
        using IWorkbook workbook = WorkbookFactory.Create(excelStream);
        using MemoryStream output = new();
        using (WordprocessingDocument document = WordprocessingDocument.Create(
                   output, WordprocessingDocumentType.Document))
        {
            MainDocumentPart mainPart = document.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());
            Body body = mainPart.Document.Body!;

            for (int sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
            {
                ISheet sheet = workbook.GetSheetAt(sheetIndex);
                body.AppendChild(CreateParagraph(sheet.SheetName, bold: true, size: 28));

                W.Table table = CreateTable();
                for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
                {
                    IRow? row = sheet.GetRow(rowIndex);
                    if (row is null)
                    {
                        continue;
                    }

                    W.TableRow tableRow = new();
                    for (int cellIndex = 0; cellIndex < row.LastCellNum; cellIndex++)
                    {
                        ICell? cell = row.GetCell(cellIndex);
                        tableRow.AppendChild(new W.TableCell(
                            CreateParagraph(GetCellText(cell), bold: false, size: 20)));
                    }
                    table.AppendChild(tableRow);
                }

                body.AppendChild(table);
                body.AppendChild(new W.Paragraph());
            }

            mainPart.Document.Save();
        }

        return output.ToArray();
    }


    private static byte[] BuildDocxFromLines(IEnumerable<string> lines)
    {
        using MemoryStream output = new();
        using (WordprocessingDocument document = WordprocessingDocument.Create(
                   output, WordprocessingDocumentType.Document))
        {
            MainDocumentPart mainPart = document.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());
            Body body = mainPart.Document.Body!;
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    body.AppendChild(new W.Paragraph());
                    continue;
                }
                body.AppendChild(CreateParagraph(line, bold: false, size: 22));
            }
            mainPart.Document.Save();
        }
        return output.ToArray();
    }

    private static W.Paragraph CreateParagraph(string? text, bool bold, int size)
    {
        W.RunProperties runProperties = new();
        if (bold)
        {
            runProperties.AppendChild(new W.Bold());
        }
        runProperties.AppendChild(new W.FontSize { Val = size.ToString(CultureInfo.InvariantCulture) });
        W.Run run = new(runProperties, new W.Text(text ?? string.Empty)
        {
            Space = SpaceProcessingModeValues.Preserve
        });
        return new W.Paragraph(run);
    }

    private static W.Table CreateTable()
    {
        W.TableProperties properties = new(
            new W.TableBorders(
                new W.TopBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.BottomBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.LeftBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.RightBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.InsideHorizontalBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.InsideVerticalBorder { Val = W.BorderValues.Single, Size = 4 }));
        return new W.Table(properties);
    }

    private static string GetCellText(ICell? cell)
    {
        if (cell is null)
        {
            return string.Empty;
        }
        try
        {
            return cell.CellType switch
            {
                CellType.Numeric => cell.NumericCellValue.ToString("0.####", CultureInfo.InvariantCulture),
                CellType.Boolean => cell.BooleanCellValue ? "TRUE" : "FALSE",
                CellType.Formula => cell.CachedFormulaResultType == CellType.Numeric
                    ? cell.NumericCellValue.ToString("0.####", CultureInfo.InvariantCulture)
                    : cell.StringCellValue,
                _ => cell.StringCellValue ?? string.Empty
            };
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }
}
