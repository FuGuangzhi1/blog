using Blog.Fu.Common.Extensions;
using Blog.Fu.Primitives.Attributes;
using Blog.Fu.Common.Helper.Excel.Dictionary;
using Blog.Fu.Common.Helper.Linq;

using ClosedXML.Excel;
using ExcelDataReader;

using System.Data;
using System.Text;

namespace Blog.Fu.Common.Helper.Excel;

// 修改人：fgz
// 修改时间：2026-12-08 15:20
// 修改内容：NPOI 替换为 ClosedXML（写 xlsx）+ ExcelDataReader（读 xls/xlsx），
//           移除 NPOI 传递的 ImageSharp 漏洞依赖与 OSMF EULA 要求。
public static class ExcelHelper
{
    static ExcelHelper()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    /// <summary>
    /// 创建 Excel（ClosedXML 仅输出 xlsx；isXls 参数保留兼容）
    /// </summary>
    public static IXLWorkbook ListToExcel<T>(this IEnumerable<T>? dataList,
                                    string? sheetName = default,
                                    bool isXls = default,
                                    string dateFormat = "yyyy-MM-dd HH:mm:ss")
    {
        _ = isXls;
        if (dataList is null)
        {
            throw new ArgumentNullException(nameof(dataList));
        }

        XLWorkbook workbook = new();
        Type type = typeof(T);
        System.Reflection.PropertyInfo[] properties = type.GetProperties();
        IXLWorksheet sheet = workbook.Worksheets.Add(sheetName ?? type.Name);
        sheet.Style.Font.FontName = "黑体";

        SortSet sortSet = new();
        properties.MyForEach(property =>
        {
            if (Attribute.GetCustomAttribute(property, typeof(TitleAttribute), false) is not TitleAttribute titleAttribute)
            {
                return;
            }

            if (Attribute.GetCustomAttribute(property, typeof(SortAttribute), false) is not SortAttribute sortAttribute)
            {
                return;
            }

            sortSet.Add(sortAttribute.Sort, titleAttribute.Title);
        });

        int headerIndex = 1;
        sortSet.Get.MyForEach(value =>
        {
            sheet.Column(headerIndex).Width = (value.Contains("时间") || value.Contains("Time") ? 15 : value.Length) * 2;
            WriteCell(sheet.Cell(1, headerIndex), value);
            headerIndex++;
        });

        dataList!.MyForEach((dataRow, rowIndex) =>
        {
            sortSet.Clear();
            int columnIndex = 1;
            properties.MyForEach(property =>
            {
                if (Attribute.GetCustomAttribute(property, typeof(SortAttribute), false) is not SortAttribute sortAttribute)
                {
                    return;
                }

                string value = dataRow?.GetPropertyValue(property.Name)?.ToString() ?? string.Empty;
                bool isDate = DateTime.TryParse(value, out DateTime result);
                sortSet.Add(sortAttribute.Sort, isDate ? result.ToString(dateFormat) : value);
            });
            sortSet.Get.MyForEach(value => WriteCell(sheet.Cell(rowIndex + 2, columnIndex++), value));
        });

        return workbook;
    }

    /// <summary>
    /// xls or xlsx file stream into DataTableList
    /// </summary>
    public static IEnumerable<DataTable>? StreamToDataTableList(this Stream stream, bool isShowColumns = default)
    {
        stream.Position = 0;
        using IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream);
        DataSet dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
        {
            ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = false }
        });

        foreach (DataTable rawTable in dataSet.Tables)
        {
            yield return ToDataTable(rawTable, isShowColumns);
        }
    }

    /// <summary>
    /// xls or xlsx file stream into DataTable
    /// </summary>
    public static DataTable ToDataTable(this Stream stream, bool isShowColumns = default)
    {
        return StreamToDataTableList(stream, isShowColumns)?.FirstOrDefault()
            ?? throw new Exception("Excel file not data");
    }

    private static DataTable ToDataTable(DataTable rawTable, bool isShowColumns)
    {
        DataTable table = new(rawTable.TableName);
        if (rawTable.Rows.Count == 0)
        {
            return table;
        }

        DataRow header = rawTable.Rows[0];
        int columns = rawTable.Columns.Count;
        for (int i = 0; i < columns; i++)
        {
            string name = header[i]?.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                name = isShowColumns ? $"Columns{i}" : $"Column{i}";
            }

            string uniqueName = name;
            int suffix = 1;
            while (table.Columns.Contains(uniqueName))
            {
                uniqueName = $"{name}_{suffix++}";
            }
            table.Columns.Add(uniqueName);
        }

        for (int rowIndex = 1; rowIndex < rawTable.Rows.Count; rowIndex++)
        {
            DataRow source = rawTable.Rows[rowIndex];
            DataRow target = table.NewRow();
            bool hasValue = false;
            for (int column = 0; column < columns; column++)
            {
                object? value = source[column];
                if (value is DBNull)
                {
                    value = null;
                }
                target[column] = value ?? DBNull.Value;
                if (value is not null && value.ToString()?.Length > 0)
                {
                    hasValue = true;
                }
            }

            if (hasValue)
            {
                table.Rows.Add(target);
            }
        }

        return table;
    }

    private static void WriteCell(IXLCell cell, string value)
    {
        cell.Value = value is "True" or "False" ? value == "True" ? "是" : "否" : value;
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
    }
}
