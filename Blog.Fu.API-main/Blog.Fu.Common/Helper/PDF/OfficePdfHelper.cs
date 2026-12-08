using ClosedXML.Excel;

using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace Blog.Fu.Common.Helper.PDF;

// 新增人：fgz
// 新增时间：2026-12-08 12:10
// 新增内容：用 QuestPDF + PdfPig + ClosedXML 替换 Spire.PDF/Spire.Xls。
//           Excel→PDF 复用 QuestPDF 表格渲染；PDF→Excel 按页提取文本写入工作表。
// 修改人：fgz
// 修改时间：2026-12-08 15:20
// 修改内容：NPOI 换为 ClosedXML，移除 NPOI 传递的 ImageSharp 漏洞依赖。
/// <summary>
/// Office 与 PDF 互转辅助（开源组件实现）
/// </summary>
public static class OfficePdfHelper
{
    /// <summary>
    /// Excel 转 PDF
    /// </summary>
    public static byte[] ExcelToPDF(this Stream stream)
    {
        return stream.StreamToPDF();
    }

    /// <summary>
    /// PDF 转 Excel（按页提取文本，每行一个单元格；不保留原版式）
    /// </summary>
    public static byte[] PDFToExcel(this Stream stream)
    {
        stream.Position = 0;
        using PdfDocument pdf = PdfDocument.Open(stream);
        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add("Sheet1");

        int rowIndex = 1;
        foreach (Page page in pdf.GetPages())
        {
            string text = page.Text ?? string.Empty;
            foreach (string line in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                sheet.Cell(rowIndex++, 1).Value = line;
            }

            // 页与页之间留一个空行，便于阅读
            rowIndex++;
        }

        using MemoryStream output = new();
        workbook.SaveAs(output);
        return output.ToArray();
    }
}
