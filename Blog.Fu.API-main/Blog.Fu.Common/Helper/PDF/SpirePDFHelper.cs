
using Spire.Pdf;
using Spire.Xls;

using System.Reflection;



namespace Blog.Fu.Common.Helper.PDF;

public static class SpirePDFHelper
{

    /// <summary>
    /// excel convert pdf 
    /// </summary>
    /// <param name="stream">You need to release yourself</param>
    public static byte[] ExcelToPDF(this Stream stream)
    {
        Workbook w = new();
        w.破解方法().LoadFromStream(stream);
        using MemoryStream memoryStream = new();
        w.破解方法().SaveToStream(memoryStream, Spire.Xls.FileFormat.PDF);
        return memoryStream.ToArray();
    }
    /// <summary>
    ///  pdf convert  excel
    /// </summary>
    /// <param name="stream">You need to release yourself</param>
    public static byte[] PDFToExcel(this Stream stream)
    {
        PdfDocument p = new();
        p.破解方法().LoadFromStream(stream);
        using MemoryStream memoryStream = new();
        p.破解方法().SaveToStream(memoryStream, Spire.Pdf.FileFormat.XLSX);
        return memoryStream.ToArray();
    }

    private static readonly string[] value = ["Spire.Spreadsheet", "Spire.DocViewer.Wpf"];

    /// <summary>
    /// Spire 全家桶破解 去除水印
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="t"></param>
    /// <returns></returns>
    public static T 破解方法<T>(this T t)
    {
        PropertyInfo internalLicense = t!.GetType().GetProperty("InternalLicense", BindingFlags.NonPublic | BindingFlags.Instance)!;
        object? typeLic = internalLicense.PropertyType.Assembly.CreateInstance(internalLicense.PropertyType!.GetTypeInfo()!.FullName!);
        FieldInfo[] fields = typeLic!.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (FieldInfo item in fields)
        {
            if (item.FieldType.FullName == "System.String[]")
            {
                item.SetValue(typeLic, value);
            }
            else if (item.FieldType.IsEnum)
            {
                item.SetValue(typeLic, 3);
            }
        }
        internalLicense.SetValue(t, typeLic);
        return t;
    }


}

