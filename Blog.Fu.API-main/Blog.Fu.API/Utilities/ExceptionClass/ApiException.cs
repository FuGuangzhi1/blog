namespace Blog.Fu.API.Utilities.ExceptionClass;

/// <summary>
/// 
/// </summary>
internal sealed class MyFormatException : Exception
{
    private readonly string _message = "数据格式错误";

    public MyFormatException(string? message = null)
    {
        _message = message ?? _message;
    }
    public override string Message => _message;
}
/// <summary>
/// 
/// </summary>
internal sealed class FileNotExistsException(string url) : Exception
{
    public string Url { get; } = url;
}
