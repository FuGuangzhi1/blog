using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.Excel;
using Blog.Fu.Common.Helper.Linq;
using QuestPDF.Drawing;
using QuestPDF.Elements.Table;
using QuestPDF.Helpers;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Previewer;


namespace Blog.Fu.Common.Helper.PDF;

public static class QuestPDFHelper
    {
    /// <summary>
    /// xls or xlsx file stream to PDF
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="isXlsx"></param>
    /// <returns></returns>
    public static byte[] StreamToPDF(this Stream stream)
    {
        System.Data.DataTable dataTable = stream.StreamToDataTableList()?.FirstOrDefault() ?? throw new Exception("excel 没有数据");
        uint rowCount = dataTable.Rows.Count.ToUint();
        uint columnCount = dataTable.Columns.Count.ToUint();

        FontManager.RegisterFontWithCustomName("ChineseFont", System.IO.File.OpenRead("./wwwroot/fonts/SIMKAI.TTF"));
        // code in your main method
        Document document = Document.Create(container =>
        {
            TextStyle titleStyle = TextStyle.Default.FontSize(9).FontFamily("ChineseFont").FontColor(Colors.Black);
            _ = container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);
                // page content
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        Enumerable.Range(0, columnCount.ToInt32()).MyForEach(_ => columns.RelativeColumn());
                    });
                    List<List<ExcelDataObject>> excelDataTables = [];
                    for (uint r = 0; r < rowCount; r++)
                    {
                        List<ExcelDataObject> excelDataTable = [];
                        for (uint c = 0; c < columnCount; c++)
                        {
                            string text = dataTable.Rows[r.ToInt32()][c.ToInt32()]?.ToString() ?? "";
                            ExcelDataObject data = new()
                            {
                                RowIndex = r,
                                ColumnIndex = c,
                                ColumnSpan = 1,
                                RowSpan = 1,
                                Value = text
                            };
                            if (text.IsNullOrEmpty())
                            {
                                data.IsShow = false;
                                ExcelDataObject? lastShowData = excelDataTable.LastOrDefault(x => x.IsShow);
                                if (lastShowData != null)
                                {
                                    lastShowData.ColumnSpan += 1;
                                    excelDataTable[index: lastShowData.ColumnIndex.ToInt32()] = lastShowData;
                                }
                            }
                            else
                            {
                                data.IsShow = true;
                            }
                            excelDataTable.Add(item: data);
                        }
                        excelDataTables.Add(excelDataTable);
                        if (r > 1 && r < rowCount - 1)
                        {
                            Enumerable.Range(0, columnCount.ToInt32()).MyForEach(index =>
                            {
                                if (!dataTable.Rows[r.ToInt32()][index].IsNullOrEmpty()
                                && dataTable.Rows[r.ToInt32() + 1][index].IsNullOrEmpty())
                                {
                                    ExcelDataObject lastData = excelDataTables[r.ToInt32()][index];
                                    lastData.RowSpan += 1;
                                    excelDataTables[r.ToInt32()][index] = lastData;
                                }
                            });

                        }

                    }
                    Console.WriteLine(excelDataTables.ToJSONNoHtml());
                    excelDataTables.ForEach(collection =>
                    {
                        foreach (ExcelDataObject item in collection)
                        {
                            if (!item.IsShow)
                            {
                                continue;
                            }

                            if (item.ColumnSpan > 1)
                            {
                                item.IsColumnSpan = true;
                            }

                            if (item.RowSpan > 1)
                            {
                                item.IsRowSpan = true;
                            }

                            _ = table.Cell().IsColumnSpan(item.IsColumnSpan, item.ColumnSpan)
                                 .IsRowSpan(item.IsRowSpan, item.RowSpan)
                                 .Element(Block).Text(item.Value).Style(titleStyle);

                        }
                    }

                    );
                });
            });
        });
        // use the following invocation
        document.ShowInPreviewer();
        static IContainer Block(IContainer container)
        {
            return container.Border(1).BorderColor(Colors.Black);
        }

        return document.GeneratePdf();
    }

    public static ITableCellContainer IsColumnSpan(this ITableCellContainer tableCellContainer, bool isColumnSpan, uint columnSpan)
    {
        return isColumnSpan ? tableCellContainer.ColumnSpan(columnSpan) : tableCellContainer;
    }

    public static ITableCellContainer IsRowSpan(this ITableCellContainer tableCellContainer, bool isRowSpan, uint rowSpan)
    {
        return isRowSpan ? tableCellContainer.RowSpan(rowSpan) : tableCellContainer;
    }
}

internal class ExcelDataObject
{
    public uint RowIndex { get; set; }
    public uint ColumnIndex { get; set; }
    public bool IsShow { get; set; }
    public bool IsColumnSpan { get; set; }
    public bool IsRowSpan { get; set; }
    public uint ColumnSpan { get; set; }
    public uint RowSpan { get; set; }
    public string? Value { get; set; }

}