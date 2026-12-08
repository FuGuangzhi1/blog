using ClosedXML.Excel;

using System.Reflection;

namespace Blog.Fu.Common.Helper.Excel.Extensions;

public static class ExcelExension
{
    private static BindingFlags BindingFlags { get; }
        = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public | BindingFlags.Static;
    // 修改人：fgz
    // 修改时间：2026-12-08 15:20
    // 修改内容：Excel 写入组件由 NPOI 换成 ClosedXML。
    public static byte[] ExeclTobyte(this IXLWorkbook workBook)
    {
        using MemoryStream ms = new();
        workBook.SaveAs(ms);
        return ms.ToArray();
    }
    /// <summary>
    /// circulation
    /// </summary>
    /// <param name="sources"></param>
    /// <param name="action"></param>
    /// <typeparam name="TSource"></typeparam>
    public static void ForEach<TSource>(this IEnumerable<TSource> sources, Action<TSource> action)
    {
        if (sources == null || !sources.Any())
        {
            return;
        }

        foreach (TSource source in sources)
        {
            action(source);
        }
    }
    /// <summary>
    /// circulation
    /// </summary>
    /// <param name="sources"></param>
    /// <param name="action"></param>
    /// <typeparam name="TSource"></typeparam>
    public static void ForEach<TSource>(this Span<TSource> sources, Action<TSource> action)
    {
        foreach (TSource source in sources)
        {
            action(source);
        }
    }
    /// <summary>
    /// circulation
    /// </summary>
    /// <param name="sources"></param>
    /// <param name="action"></param>
    /// <typeparam name="TSource"></typeparam>
    public static void ForEach<TSource>(this IEnumerable<TSource>? sources, Action<TSource> action, ref bool isBreak)
    {
        if (sources == null || !sources.Any())
        {
            return;
        }

        if (sources is not null)
        {
            foreach (TSource source in sources)
            {
                action(source);
                if (isBreak)
                {
                    break;
                }
            }
        }
    }
    public static void ForEach<TSource>(this IEnumerable<TSource> sources, Action<TSource, int> action)
    {
        if (sources == null || !sources.Any())
        {
            return;
        }

        int count = 0;
        foreach (TSource source in sources) { action(source, count); count++; }
    }
    public static unsafe void ForEach<TSource>(this IEnumerable<TSource> sources, delegate*<TSource, int, void> action)
    {
        if (sources == null || !sources.Any())
        {
            return;
        }

        int count = 0;
        foreach (TSource source in sources) { action(source, count); count++; }
    }

    public static unsafe void For<TSource>(this IEnumerable<TSource> sources, delegate*<TSource, int, void> action)
    {
        if (sources == null || !sources.Any())
        {
            return;
        }

        int count = 0;
        IEnumerator<TSource> enumerator = sources.GetEnumerator();
        while (enumerator.MoveNext())
        {
            action(enumerator.Current, ++count);
        }
    }
    public static unsafe void For<TSource>(this IEnumerable<TSource> sources, delegate*<(TSource, int), void> action)
    {
        if (sources == null || !sources.Any())
        {
            return;
        }

        int count = 0;
        IEnumerator<TSource> enumerator = sources.GetEnumerator();
        while (enumerator.MoveNext())
        {
            action((enumerator.Current, ++count));
        }
    }
    public static unsafe void For<TSource>(this IEnumerable<TSource> sources, Action<TSource, int> action)
    {
        if (sources == null || !sources.Any())
        {
            return;
        }

        int count = 0;
        IEnumerator<TSource> enumerator = sources.GetEnumerator();
        while (enumerator.MoveNext())
        {
            action(enumerator.Current, ++count);
        }
    }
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
}

