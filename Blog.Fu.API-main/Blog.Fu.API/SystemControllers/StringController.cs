namespace Blog.Fu.API.SystemControllers;
[NonController]

/// <summary>
/// 
/// </summary>
public sealed class StringController : IAutoApi
{
    /// <summary>
    /// 
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    [Anonymity]
    public string AddZeroWightString(string name)
    {
        return string.Join("", name.ToArray().Select(x => x + "\u200b"));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public string? TestDL()
    {
        return Name;
    }
}
