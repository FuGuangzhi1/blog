namespace Blog.Fu.Common.Extensions;

public static partial class Extensions
{
    /// <summary>
    /// 计算日期星期几
    /// </summary>
    /// <param name="dtNow">日期（DateTime类型）</param>
    /// <returns></returns>
    public static string CaculateWeekDay(this DateTime dtNow)
    {
        var weekdays = new string[] { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六" };
        return weekdays[(int)dtNow.DayOfWeek];
    }

    /// <summary>
    /// 计算日期星期几
    /// </summary>
    /// <param name="dtNow">日期（DateTime类型）</param>
    /// <returns></returns>
    public static int CaculateWeekDayNumber(this DateTime dtNow)
    {
        return (int)dtNow.DayOfWeek;
    }
}
