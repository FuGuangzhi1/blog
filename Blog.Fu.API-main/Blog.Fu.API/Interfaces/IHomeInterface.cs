namespace Blog.Fu.API.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IHomeInterface
{
    /// <summary>
    /// Find menuData by ID
    /// </summary>
    /// <returns></returns>
    public Task<IActionResult> FindMenuDataByIDAsync();
}

