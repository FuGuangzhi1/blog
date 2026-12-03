using Blog.Fu.Entities.DomainModels.Account;

namespace Blog.Fu.API.Services.API;

/// <summary>
/// 视频模块
/// </summary>
[Role("主角")]
[TypeFilter(type: typeof(WhiteListIPValidateAttribute))]
public sealed class VideoService(IWebHostEnvironment hostingEnvironment, BlogDBContext dBContext) : IAutoApi, IVideoService
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<dynamic> GetVideoUrl()
    {
        return await dBContext.FileDatas.Select(x => new { x.FileName, x.GuidName }).ToListAsync();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [FileFormat("mp4")]
    public async Task<IActionResult> AddVideoAsync(IFormFile file)
    {
        string extension = Path.GetExtension(file.FileName);
        string fileName = DateTime.Now.ToString("yyMMddHHmmssfffff") + extension;
        string path = hostingEnvironment.WebRootPath + $@"/video/";
        path.CreateFile();
        await using FileStream stream = new(path + fileName, FileMode.Create);
        await file.CopyToAsync(stream);

        _ = dBContext.FileDatas.Add(new FileData
        {
            GuidName = fileName,
            FileName = file.FileName
        });
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "添加成功");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="files"></param>
    /// <returns></returns>
    [FileFormat("mp4")]
    public async Task<IActionResult> AddVideoList(IEnumerable<IFormFile> files)
    {
        if (!files.Any())
        {
            return Error(message: "请上传文件");
        }

        List<FileData> fileDataList = [];
        // 修改人：fgz
        // 修改时间：2026-12-03 18:08
        // 修改内容：MyForEach 接收 Action，async lambda 会变成 async void，文件可能没写完就保存数据库；
        //           改为 foreach + await，并限制扩展名。
        string videoRoot = Path.Combine(hostingEnvironment.WebRootPath, "video");
        _ = Directory.CreateDirectory(videoRoot);
        foreach (IFormFile file in files)
        {
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedVideoExtensions.Contains(extension))
            {
                return Error(message: $"不支持的视频格式:{extension}", state: 400);
            }

            string fileName = DateTime.Now.ToString("yyMMddHHmmssfffff") + extension;
            await using FileStream stream = new(Path.Combine(videoRoot, fileName), FileMode.Create);
            await file.CopyToAsync(stream);
            fileDataList.Add(new FileData
            {
                GuidName = fileName,
                FileName = file.FileName
            });
        }
        await dBContext.FileDatas.AddRangeAsync(fileDataList);
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "添加成功");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="formFile"></param>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public IActionResult AddVideoBase64(string formFile, string fileName)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 18:09
        // 修改内容：fileName 由客户端传入且直接拼进 wwwroot/video 路径，可路径穿越创建任意文件；
        //           改为只取文件名并限制扩展名。
        string safeFileName = Path.GetFileName(fileName);
        string extension = Path.GetExtension(safeFileName).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(safeFileName) || !allowedVideoExtensions.Contains(extension))
        {
            return Error(message: "非法的文件名", state: 400);
        }

        return formFile.ToFileAndSave(Path.Combine(hostingEnvironment.WebRootPath, "video", safeFileName)) ? Succee() : Error();
    }

    // 新增人：fgz
    // 新增时间：2026-12-03 18:09
    // 新增内容：视频上传允许的扩展名白名单。
    private static readonly HashSet<string> allowedVideoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4", ".webm", ".ogg", ".mov", ".m4v", ".avi"
    };
}