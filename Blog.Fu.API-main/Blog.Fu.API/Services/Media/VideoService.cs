using Blog.Fu.Entities.DomainModels.Account;

namespace Blog.Fu.API.Services;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// 视频模块
/// </summary>
[TypeFilter(type: typeof(WhiteListIPValidateAttribute))]
public sealed class VideoService(IWebHostEnvironment hostingEnvironment, BlogDBContext dBContext) : IAutoApi, IVideoService
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<dynamic> GetVideoUrl()
    {
        // 修改人：fgz
        // 修改时间：2026-12-04 16:10
        // 修改内容：原来查询全部 FileData，会把图片/头像也当成视频返回；
        //           这里过滤掉图片与头像目录，并补上主键与创建时间供前端展示、下载和删除。
        return await dBContext.FileDatas
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                        x.GuidName != null &&
                        !x.GuidName.StartsWith("picture/") &&
                        !x.GuidName.StartsWith("avatar/"))
            .OrderByDescending(x => x.CreateTime)
            .Select(x => new
            {
                id = x.ID,
                fileName = x.FileName,
                guidName = x.GuidName,
                createTime = x.CreateTime
            })
            .ToListAsync();
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 16:10
    // 新增内容：视频下载与删除接口，前端用 blob 下载，避免跨域 a[download] 失效。
    /// <summary>
    /// 下载视频
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<IActionResult> GetVideoDownloadAsync(Guid id)
    {
        FileData? fileData = await dBContext.FileDatas
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (fileData is null || string.IsNullOrWhiteSpace(fileData.GuidName))
        {
            return Error(message: "视频不存在或已删除", state: 404);
        }

        string physicalPath = Path.Combine(hostingEnvironment.WebRootPath, "video",
            Path.GetFileName(fileData.GuidName));
        if (!File.Exists(physicalPath))
        {
            return Error(message: "视频文件不存在", state: 404);
        }

        string downloadName = string.IsNullOrWhiteSpace(fileData.FileName)
            ? Path.GetFileName(physicalPath)
            : fileData.FileName;
        FileStream stream = new(physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return new FileStreamResult(stream, "application/octet-stream")
        {
            FileDownloadName = downloadName,
            EnableRangeProcessing = true
        };
    }

    /// <summary>
    /// 删除视频（软删除并删除物理文件）
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<IActionResult> RemoveVideoAsync(Guid id)
    {
        FileData? fileData = await dBContext.FileDatas
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (fileData is null)
        {
            return Warning(message: "视频不存在或已删除", data: new { id });
        }

        fileData.IsDeleted = true;
        fileData.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(fileData.GuidName))
        {
            string physicalPath = Path.Combine(hostingEnvironment.WebRootPath, "video",
                Path.GetFileName(fileData.GuidName));
            try
            {
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }
            catch (IOException)
            {
                // 文件被占用时保留物理文件，数据库已软删除。
            }
        }

        return Success(message: "删除成功", data: new { id });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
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
        return Success(message: "添加成功");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="files"></param>
    /// <returns></returns>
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
        return Success(message: "添加成功");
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

        return formFile.ToFileAndSave(Path.Combine(hostingEnvironment.WebRootPath, "video", safeFileName)) ? Success() : Error();
    }

    // 新增人：fgz
    // 新增时间：2026-12-03 18:09
    // 新增内容：视频上传允许的扩展名白名单。
    private static readonly HashSet<string> allowedVideoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4", ".webm", ".ogg", ".mov", ".m4v", ".avi"
    };
}