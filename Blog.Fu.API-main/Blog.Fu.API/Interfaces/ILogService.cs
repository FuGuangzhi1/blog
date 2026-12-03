namespace Blog.Fu.API.Interfaces;
/// <summary>
/// 
/// </summary>
public interface ILogInterface
{
    /// <summary>
    /// 
    /// </summary>
    public enum LogType
    {
        /// <summary>
        /// 
        /// </summary>
        [Description("成功")]
        Succe,
        /// <summary>
        /// 
        /// </summary>
        [Description("错误")]
        Error,
        /// <summary>
        /// 
        /// </summary>
        [Description("警告")]
        Warning,
        /// <summary>
        /// 
        /// </summary>
        [Description("提示")]
        Info
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    /// <param name="Content"></param>
    /// <returns></returns>
    public Task<int> WriteLogAsync(LogType type, string Content);
}