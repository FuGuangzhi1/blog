using Blog.Fu.Common.Helper.Linq;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace Blog.Fu.Common.Extensions;

/// <summary>
/// 类型转化扩展
/// </summary>
public static partial class Extensions
{
    private static BindingFlags BindingFlags { get; }
        = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public | BindingFlags.Static;

    /// <summary>
    /// 获取某属性值
    /// </summary>
    /// <param name="object">对象</param>
    /// <param name="propertyName">属性名</param>
    /// <returns></returns>
    public static object? GetPropertyValue(this object @object, string propertyName)
    {
        return @object?.GetType()?.GetProperty(propertyName, BindingFlags)?.GetValue(@object);
    }

    /// <summary>
    /// 设置某属性值
    /// </summary>
    /// <param name="object">对象</param>
    /// <param name="propertyName">属性名</param>
    /// <param name="value">值</param>
    /// <returns></returns>
    public static void SetPropertyValue(this object @object, string propertyName, object value)
    {
        @object?.GetType()?.GetProperty(propertyName)?.SetValue(@object, value);
    }

    public static ObservableCollection<T> ToObservableCollection<T>(this IEnumerable<T> ts)
    {
        return new(ts);
    }

    /// <summary>
    /// string
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string ToStringTrim<T>(this T value)
    {
        try
        {
            return value!.ToString()!.Trim();
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// string
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string ListToString<T>(this IEnumerable<T> value)
    {
        StringBuilder stringBuilder = new();
        value.MyForEach(x => stringBuilder.Append(x));
        return stringBuilder.ToString();
    }

    /// <summary>
    /// int
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static int ToInt32<T>(this T value)
    {
        return value == null ? 0 : !int.TryParse(value.ToStringTrim(), out int result) ? 0 : result;
    }

    /// <summary>
    /// ulong
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static ulong TouLong32<T>(this T value)
    {
        return value == null ? 0 : !ulong.TryParse(value.ToStringTrim(), out ulong result) ? 0 : result;
    }

    /// <summary>
    /// long
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static long ToLong<T>(this T value)
    {
        return value == null ? 0 : !long.TryParse(value.ToStringTrim(), out long result) ? 0 : result;
    }

    /// <summary>
    /// float
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static float ToFloat<T>(this T value)
    {
        return value == null ? 0 : !float.TryParse(value.ToStringTrim(), out float result) ? 0 : result;
    }

    /// <summary>
    /// double
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static double ToDouble<T>(this T value)
    {
        return value == null ? 0 : !double.TryParse(value.ToStringTrim(), out double result) ? 0 : result;
    }

    /// <summary>
    /// decimal
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static decimal ToDecimal<T>(this T value)
    {
        return value == null ? 0 : !decimal.TryParse(value.ToStringTrim(), out decimal result) ? 0 : result;
    }

    /// <summary>
    /// Guid
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Guid ToGuid<T>(this T value)
    {
        return value == null ? Guid.Empty : !Guid.TryParse(value.ToStringTrim(), out Guid result) ? Guid.Empty : result;
    }

    /// <summary>
    /// Guid?
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Guid? ToGuidNull<T>(this T value)
    {
        return value == null ? null : !Guid.TryParse(value.ToStringTrim(), out Guid result) ? null : result;
    }

    /// <summary>
    /// GuidString
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string ToGuidStringTrim<T>(this T value)
    {
        return value.ToGuid().ToStringTrim();
    }

    /// <summary>
    /// DateTime
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static DateTime ToDateTime<T>(this T value)
    {
        return value == null ? DateTime.MinValue : !DateTime.TryParse(value.ToStringTrim(), out DateTime result) ? DateTime.MinValue : result;
    }
    /// <summary>
    /// Date
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static DateOnly ToDate<T>(this T value)
    {
        return value == null ? DateOnly.MinValue : !DateOnly.TryParse(value.ToStringTrim(), out DateOnly result) ? DateOnly.MinValue : result;
    }
    /// <summary>
    /// DateTime?
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static DateTime? ToDateTimeNull<T>(this T value)
    {
        return value == null ? null : !DateTime.TryParse(value.ToStringTrim(), out DateTime result) ? null : result;
    }

    /// <summary>
    /// 格式的 时间 字符串
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <param name="FormatStr"></param>
    /// <returns></returns>
    public static string ToDateTimeFormat<T>(this T value, string FormatStr = "yyyy-MM-dd")
    {
        DateTime datetime = value.ToDateTime();
        return datetime.ToShortDateString() == DateTime.MinValue.ToShortDateString() ? string.Empty : datetime.ToString(FormatStr);
    }

    /// <summary>
    /// bool
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool ToBool<T>(this T value)
    {
        return value != null && bool.TryParse(value.ToStringTrim(), out bool result) && result;
    }

    /// <summary>
    /// uint
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static uint ToUint<T>(this T value)
    {
        return value == null ? 0 : !uint.TryParse(value.ToStringTrim(), out uint result) ? 0 : result;
    }

    /// <summary>
    /// byte[]
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    public static byte[]? ToBytes<T>(this T value)
    {
        // 修改人：fgz
        // 修改时间：2026-12-07 18:20
        // 修改内容：原实现只支持 byte[]，字符串调用会返回 null，导致 RemoveProperty 解析空 JSON 抛异常；
        //           补上字符串 UTF8 编码分支。
        return value switch
        {
            byte[] bytes => bytes,
            string text => System.Text.Encoding.UTF8.GetBytes(text),
            _ => null
        };
    }

    /// <summary>
    /// 时间戳转为C#格式时间
    /// </summary>
    /// <param name=”timeStamp”></param>
    /// <returns></returns>
    public static DateTime ToTime<T>(this int timeStamp)
    {
        DateTime dtStart = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1), TimeZoneInfo.Local);
        long lTime = long.Parse(timeStamp + "0000000");
        TimeSpan toNow = new(lTime);
        return dtStart.Add(toNow);
    }

    /// <summary>
    /// DateTime时间格式转换为Unix时间戳格式
    /// </summary>
    /// <param name=”time”></param>
    /// <returns></returns>
    public static int ToTimeInt<T>(this DateTime time)
    {
        DateTime startTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1), TimeZoneInfo.Local);
        return (int)(time - startTime).TotalSeconds;
    }

    /// <summary>
    ///  文件转换成Base64字符串
    /// </summary>
    /// <param name="stream">文件流</param>
    /// <returns></returns>
    public static string? ToBase64(this Stream? stream)
    {
        if (stream == null)
        {
            return null;
        }

        byte[] bt = new byte[stream.Length];
        _ = stream.Read(bt, 0, bt.Length);
        string strRet = Convert.ToBase64String(bt);
        stream.Close();
        return strRet;
    }

    /// <summary>
    /// Base64字符串转换成文件
    /// </summary>
    /// <param name="string">base64字符串</param>
    /// <param name="fileName">保存文件的绝对路径</param>
    /// <returns></returns>
    public static bool ToFileAndSave(this string @string, string fileName)
    {
        bool bTrue = true;
        FileStream? fs = null;
        try
        {
            byte[] buffer = Convert.FromBase64String(@string);
            fs = new FileStream(fileName, FileMode.CreateNew);
            fs.Write(buffer, 0, buffer.Length);
        }
        catch (Exception)
        {
            bTrue = false;
        }
        finally
        {
            fs?.Close();
        }


        return bTrue;
    }

    /// <summary>
    /// Base64字符串转换成文件图片
    /// </summary>
    /// <param name="string">base64字符串</param>
    /// <returns></returns>
    public static Stream? ToFile(this string @string)
    {
        try
        {
            //将base64头部信息替换
            @string = @string.Replace("data:image/png;base64,", "").Replace("data:image/jgp;base64,", "")
                .Replace("data:image/jpg;base64,", "").Replace("data:image/jpeg;base64,", "");
            byte[] arr = Convert.FromBase64String(@string);
            return new MemoryStream(arr);
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// 获取枚举类型的描述
    /// </summary>
    /// <param name="enum"></param>
    /// <returns></returns>
    public static string ToEnumDescription(this Enum @enum)
    {
        Type type = @enum.GetType();
        MemberInfo[] memInfo = type.GetMember(@enum.ToString());
        if (memInfo.Length > 0)
        {
            object[] attrs = memInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (attrs.Length > 0)
            {
                return ((DescriptionAttribute)attrs[0]).Description;
            }
        }

        return @enum.ToString();
    }

    /// <summary>
    /// 首字母小写写
    /// </summary>
    /// <param name="string"></param>
    /// <returns></returns>
    public static string ToFirstCharLower(this string @string)
    {
        return string.IsNullOrEmpty(@string) ? @string : string.Concat(@string.First().ToString().ToLower(), @string.AsSpan(1));
    }

    /// <summary>
    /// 首字母大写
    /// </summary>
    /// <param name="string"></param>
    /// <returns></returns>
    public static string ToFirstCharUpper(this string @string)
    {
        return string.IsNullOrEmpty(@string) ? @string : string.Concat(@string.First().ToString().ToUpper(), @string.AsSpan(1));
    }

    public static bool IsNullOrEmpty(this object? @object)
    {
        return @object is null or "";
    }
    public static T IsNullOrEmptyToNewValue<T>(this T? @object, T value)
    {
        return @object is null or "" ? value : @object;
    }

    public static bool IsNotNullAndEmpty(this object? @object)
    {
        return @object is not null and not "";
    }

    public static bool IsNotNull(this object? @object)
    {
        return @object is not null;
    }

    public static bool IsNull(this object? @object)
    {
        return @object is null;
    }
    // 修改人：fgz
    // 修改时间：2026-12-04 10:43
    // 修改内容：.NET 10 编译器提示 “is not null or false” 模式冗余；按方法语义改为“非 null 且非 false”。
    public static bool IsNotNullOrFalse(this object? @object)
    {
        return @object is not null and not false;
    }
    public static bool IsTrue(this object? @object)
    {
        return @object is true;
    }
    public static int IndexOf<T>(this T[] values, T obj, int? start) where T : class
    {
        for (int i = start ?? 0, j = values.Length; i < j; i++)
        {
            if (values[i] == obj)
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// 将 Stream 转成 byte[]
    /// </summary>
    /// <param name="stream"></param>
    /// <returns></returns>
    public static byte[] StreamToBytes(this Stream stream)
    {
        byte[] bytes = new byte[stream.Length];
        _ = stream.Read(bytes, 0, bytes.Length);
        // 设置当前流的位置为流的开始 
        _ = stream.Seek(0, SeekOrigin.Begin);
        return bytes;
    }

    /// <summary>
    /// 将 byte[] 转成 Stream
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static Stream BytesToStream(this byte[] bytes)
    {
        return new MemoryStream(bytes);
    }
}