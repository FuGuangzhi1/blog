using System.Globalization;
using System.Text.RegularExpressions;

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using NPOI.SS.UserModel;
using Spire.Pdf;
using Spire.Pdf.Texts;

using W = DocumentFormat.OpenXml.Wordprocessing;

namespace Blog.Fu.API.Services.Tool;

// 新增人：fgz
// 新增时间：2026-12-05 11:10
// 新增内容：不依赖商业 Word 组件的轻量转换：
//           1) PDF 提取文本后用 OpenXML 生成 DOCX；
//           2) Excel 读取单元格后生成带表格的 DOCX。
//           避免 Spire.Doc 评估版水印。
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
        Spire.Pdf.PdfDocument document = new();
        document.LoadFromStream(pdfStream);
        StringBuilder text = new();
        foreach (PdfPageBase page in document.Pages)
        {
            PdfTextExtractor extractor = new(page);
            text.AppendLine(extractor.ExtractText(new PdfTextExtractOptions
            {
                IsExtractAllText = true
            }));
            text.AppendLine();
        }

        // 修改人：fgz 修改时间：2026-12-05 11:15
        // 修改内容：Spire.PDF 评估版会把水印文本混进提取结果，只删除水印短语本身，
        //           保留同一行里可能存在的正文。
        string cleaned = Regex.Replace(
            text.ToString().Replace("\r\n", "\n").Replace('\r', '\n'),
            @"Evaluation Warning\s*:\s*The document was created with Spire\.PDF for \.NET\.",
            string.Empty,
            RegexOptions.IgnoreCase);
        string[] lines = cleaned.Split('\n')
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


    /// <summary>
    /// 清理 Spire.PDF 评估版写入 Excel 的水印行
    /// </summary>
    /// <param name="xlsxBytes">原始 xlsx</param>
    /// <returns>清理后的 xlsx</returns>
    public static byte[] RemoveSpireWatermarkFromXlsx(byte[] xlsxBytes)
    {
        using MemoryStream input = new(xlsxBytes);
        using IWorkbook workbook = WorkbookFactory.Create(input);
        bool changed = false;
        for (int sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
        {
            ISheet sheet = workbook.GetSheetAt(sheetIndex);
            for (int rowIndex = sheet.LastRowNum; rowIndex >= 0; rowIndex--)
            {
                IRow? row = sheet.GetRow(rowIndex);
                if (row is null)
                {
                    continue;
                }
                bool watermark = false;
                for (int cellIndex = 0; cellIndex < row.LastCellNum; cellIndex++)
                {
                    ICell? cell = row.GetCell(cellIndex);
                    if (cell is not null
                        && cell.CellType == CellType.String
                        && (cell.StringCellValue.Contains("Evaluation Warning", StringComparison.OrdinalIgnoreCase)
                            || cell.StringCellValue.Contains("Spire.PDF", StringComparison.OrdinalIgnoreCase)))
                    {
                        watermark = true;
                        break;
                    }
                }
                if (watermark)
                {
                    sheet.RemoveRow(row);
                    changed = true;
                }
            }
        }
        if (!changed)
        {
            return xlsxBytes;
        }
        using MemoryStream output = new();
        workbook.Write(output);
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
