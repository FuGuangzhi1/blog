using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.Excel.Attributes;
using Blog.Fu.Common.Helper.Excel.Dictionary;
using Blog.Fu.Common.Helper.Linq;

using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

using System.Data;

namespace Blog.Fu.Common.Helper.Excel;

public static class ExcelHelper
{
    /// <summary>
    /// The set creates excel
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dataList"></param>
    /// <param name="sheetName"></param>
    /// <param name="isXls"></param>
    ///  <param name="dateFormat"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static IWorkbook ListToExcel<T>(this IEnumerable<T>? dataList,
                                    string? sheetName = default,
                                    bool isXls = default,
                                    string dateFormat = "yyyy-MM-dd HH:mm:ss")
    {
        if (dataList is null)
        {
            throw new ArgumentNullException(nameof(dataList));
            //    ArgumentNullException.ThrowIfNull(nameof(dataList));
        };
        IWorkbook workbook = isXls ? new XSSFWorkbook() : new HSSFWorkbook();
        workbook.CreateFont().FontName = "黑体";
        Type type = typeof(T);
        System.Reflection.PropertyInfo[] properties = type.GetProperties();
        ISheet sheet = workbook.CreateSheet(sheetName ?? type.Name);
        int index = 0;
        IRow row = sheet.CreateRow(index);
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
        sortSet.Get.MyForEach(value =>
        {
            sheet.SetColumnWidth(index, (value.Contains("时间") || value.Contains("Time") ? 15 : value.Length) * 2 * 256);
            CreateRow(index++, value, row);
        });
        dataList!.MyForEach((dataRow, rowIndex) =>
        {
            sortSet.Clear();
            index = 0;
            IRow row = sheet.CreateRow(++rowIndex);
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
            sortSet.Get.MyForEach(value => CreateRow(index++, value, row));
        });
        static void CreateRow(int index, string value, IRow row)
        {
            ICell cell = row.CreateCell(index);
            cell.SetCellValue(value is "True" or "False" ? value == "True" ? "是" : "否" : value);
            cell.CellStyle.Alignment = HorizontalAlignment.Center;
            cell.CellStyle.VerticalAlignment = VerticalAlignment.Center;
        }
        return workbook;
    }
    /// <summary>
    /// xls or xlsx file stream into DataTableList
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="isXlsx"></param>
    /// <param name="isShowColumns"></param>
    /// <returns></returns>
    public static IEnumerable<DataTable>? StreamToDataTableList(this Stream stream, bool isShowColumns = default)
    {
        IWorkbook workbook = WorkbookFactory.Create(stream);
        int sheetIndexLength = workbook.ActiveSheetIndex;
        for (int sheetIndex = 0; sheetIndex <= sheetIndexLength; sheetIndex++)
        {
            ISheet sheet = workbook.GetSheetAt(sheetIndex);
            yield return SheetToDataTable(sheet ?? throw new Exception("Excel file not data"), isShowColumns);
        }
    }
    /// <summary>
    /// xls or xlsx file stream into DataTableList
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="isXlsx"></param>
    /// <param name="isShowColumns"></param>
    /// <returns></returns>
    public static DataTable ToDataTable(this Stream stream, bool isShowColumns = default)
    {
        IWorkbook workbook = WorkbookFactory.Create(stream);
        ISheet sheet = workbook.GetSheetAt(0);
        return SheetToDataTable(sheet ?? throw new Exception("Excel file not data"), isShowColumns);
    }

    /// <summary>
    /// xls or xlsx file stream into DataTable
    /// </summary>
    /// <param name="sheet"></param>
    /// <param name="isShowColumns"></param>
    /// <returns></returns>
    private static DataTable SheetToDataTable(ISheet? sheet, bool isShowColumns = default)
    {
        if (sheet is null)
        {
            throw new ArgumentNullException(nameof(sheet));
            // ArgumentNullException.ThrowIfNull(nameof(sheet));
        }

        DataTable dataTable = new(sheet!.SheetName);
        IRow header = sheet.GetRow(sheet.FirstRowNum);
        int columns = 0;
        for (int i = 0; i < header.LastCellNum; i++)
        {
            string? @object = GetValueType(header.GetCell(i))?.ToString();
            dataTable.Columns.Add(@object.IsNullOrEmpty()
                ? new DataColumn(isShowColumns ? $"Columns{i}" : "")
                : new DataColumn(@object));
            columns++;
        }
        for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
        {
            DataRow dataRow = dataTable.NewRow();
            bool isHasValue = true;
            Enumerable.Range(0, columns).MyForEach(column =>
              {
                  dataRow[column] = GetValueType(sheet.GetRow(i).GetCell(column));
                  switch (dataRow[column])
                  {
                      case null:
                      case "":
                          isHasValue = false;
                          break;
                  }
              });
            if (isHasValue)
            {
                dataTable.Rows.Add(dataRow);
            }
        }
        return dataTable;
    }
    /// <summary>
    /// Gets the cell type
    /// </summary>
    /// <param name="cell"></param>
    /// <returns></returns>
    private static object? GetValueType(ICell? cell)
    {
        return cell is null
            ? cell
            : cell.CellType switch
            {
                CellType.Blank => null,
                CellType.Boolean => cell.BooleanCellValue,
                CellType.Numeric => cell.NumericCellValue,
                CellType.String => cell.StringCellValue,
                CellType.Error => cell.ErrorCellValue,
                CellType.Unknown => throw new NotImplementedException(),
                CellType.Formula => throw new NotImplementedException(),
                _ => "=" + cell.CellFormula,
            };
    }

}
