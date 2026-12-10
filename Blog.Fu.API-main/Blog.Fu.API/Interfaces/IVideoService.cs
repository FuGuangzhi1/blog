namespace Blog.Fu.API.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IVideoService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    public Task<IActionResult> AddVideoAsync(IFormFile file);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="formFile"></param>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public IActionResult AddVideoBase64(string formFile, string fileName);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    public Task<IActionResult> AddVideoList(IEnumerable<IFormFile> file);
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Task<dynamic> GetVideoUrl();
}