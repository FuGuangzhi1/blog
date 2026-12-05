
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
        // 修改人：fgz 修改时间：2026-12-05 11:00
        // 修改内容：Spire.Pdf 10.x 移除了 InternalLicense 属性，原反射代码会空引用并让
        //           PDF 转 Excel/Word 全部失败。这里改为属性不存在时安全跳过，保留对旧版本
        //           Spire.Xls 的兼容。
        try
        {
            PropertyInfo? internalLicense = t!.GetType()
                .GetProperty("InternalLicense", BindingFlags.NonPublic | BindingFlags.Instance);
            if (internalLicense is null)
            {
                return t;
            }

            object? typeLic = internalLicense.PropertyType.Assembly.CreateInstance(
                internalLicense.PropertyType.GetTypeInfo().FullName!);
            if (typeLic is null)
            {
                return t;
            }

            FieldInfo[] fields = typeLic.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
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
        }
        catch (Exception)
        {
            // 版本差异时不影响主流程，无法去水印由调用方按业务接受。
        }
        return t;
    }


}

