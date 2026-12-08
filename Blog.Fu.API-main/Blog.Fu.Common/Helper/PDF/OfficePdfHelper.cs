using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace Blog.Fu.Common.Helper.PDF;

// 新增人：fgz
// 新增时间：2026-12-08 12:10
// 新增内容：用 QuestPDF + PdfPig + NPOI 替换 Spire.PDF/Spire.Xls。
//           Excel→PDF 复用 QuestPDF 表格渲染；PDF→Excel 按页提取文本写入工作表。
//           同时删除原 SpirePDFHelper 中的商业授权绕过/去水印反射代码。
/// <summary>
/// Office 与 PDF 互转辅助（开源组件实现）
/// </summary>
public static class OfficePdfHelper
{
    /// <summary>
    /// Excel 转 PDF
    /// </summary>
    /// <param name="stream">Excel 流，调用方负责释放</param>
    /// <returns>PDF 字节</returns>
    public static byte[] ExcelToPDF(this Stream stream)
    {
        return stream.StreamToPDF();
    }

    /// <summary>
    /// PDF 转 Excel（按页提取文本，每行一个单元格；不保留原版式）
    /// </summary>
    /// <param name="stream">PDF 流，调用方负责释放</param>
    /// <returns>XLSX 字节</returns>
    public static byte[] PDFToExcel(this Stream stream)
    {
        stream.Position = 0;
        using PdfDocument pdf = PdfDocument.Open(stream);
        using XSSFWorkbook workbook = new();
        ISheet sheet = workbook.CreateSheet("Sheet1");

        int rowIndex = 0;
        foreach (Page page in pdf.GetPages())
        {
            string text = page.Text ?? string.Empty;
            foreach (string line in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                IRow row = sheet.CreateRow(rowIndex++);
                row.CreateCell(0).SetCellValue(line);
            }

            // 页与页之间留一个空行，便于阅读
            rowIndex++;
        }

        using MemoryStream output = new();
        workbook.Write(output);
        return output.ToArray();
    }
}
