using Blog.Fu.EFCore.Data.DefaultDataConfig;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

// 新增人：fgz
// 新增时间：2026-12-04 10:50
// 新增内容：图库服务。图片保存到 wwwroot/picture，元数据写入 FileData，
//           提供分页列表、上传与软删除，补齐菜单“珍藏 - 图片”。
/// <summary>
/// 图库服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="hostingEnvironment"></param>
public sealed class PictureService(BlogDBContext dBContext,
    IWebHostEnvironment hostingEnvironment) : IAutoApi
{
    /// <summary>
    /// 图片存储子目录（相对 wwwroot）
    /// </summary>
    private const string PictureFolder = "picture";

    /// <summary>
    /// 图片列表
    /// </summary>
    /// <param name="page"></param>
    /// <param name="size"></param>
    /// <param name="keyword"></param>
    /// <returns></returns>
    public async Task<IActionResult> GetPictureListAsync(int page = 1, int size = 24, string? keyword = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        IQueryable<FileData> query = dBContext.FileDatas
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.GuidName != null && x.GuidName.StartsWith(PictureFolder + "/"));

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x => x.FileName != null && x.FileName.Contains(key));
        }

        int total = await query.CountAsync();
        List<PictureDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new PictureDto
            {
                ID = x.ID,
                FileName = x.FileName,
                Url = "/" + x.GuidName,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        return Success(data: new { total, items }, total: total);
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 11:20
    // 新增内容：公开图库列表，前台“相册”页面无需登录即可浏览。
    /// <summary>
    /// 公开图库列表
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <param name="keyword">文件名关键字</param>
    /// <returns></returns>
    public async Task<IActionResult> GetPublicPictureListAsync(int page = 1, int size = 24, string? keyword = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 60);

        IQueryable<FileData> query = dBContext.FileDatas
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.GuidName != null && x.GuidName.StartsWith(PictureFolder + "/"));

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x => x.FileName != null && x.FileName.Contains(key));
        }

        int total = await query.CountAsync();
        List<PictureDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new PictureDto
            {
                ID = x.ID,
                FileName = x.FileName,
                Url = "/" + x.GuidName,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        return Success(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 上传图片（管理员）
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    public async Task<IActionResult> UploadPictureAsync(IFormFile file)
    {
        string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedPictureExtensions.Contains(extension))
        {
            return Error(message: "不支持的图片格式", state: 400);
        }

        if (file.Length <= 0 || file.Length > 10 * 1024 * 1024)
        {
            return Error(message: "图片大小需在 10MB 以内", state: 400);
        }

        string relativePath = $"{PictureFolder}/{GuidHelper.GetNewSqlGuid():N}{extension}";
        string physicalRoot = Path.Combine(hostingEnvironment.WebRootPath, PictureFolder);
        _ = Directory.CreateDirectory(physicalRoot);

        string physicalPath = Path.Combine(hostingEnvironment.WebRootPath,
            relativePath.Replace('/', Path.DirectorySeparatorChar));
        await using (FileStream stream = new(physicalPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        FileData fileData = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            FileName = Path.GetFileName(file.FileName),
            GuidName = relativePath
        };
        fileData.InitDomainEntity();
        _ = await dBContext.FileDatas.AddAsync(fileData);
        _ = await dBContext.SaveChangesAsync();

        return Success(message: "图片上传成功", data: new PictureDto
        {
            ID = fileData.ID,
            FileName = fileData.FileName,
            Url = "/" + relativePath,
            CreateTime = fileData.CreateTime
        });
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 16:00
    // 新增内容：图片下载接口。前端用带 token 的 blob 请求下载，避免跨域 a[download] 失效。
    /// <summary>
    /// 下载图片
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<IActionResult> GetPictureDownloadAsync(Guid id)
    {
        FileData? fileData = await dBContext.FileDatas.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (fileData is null || string.IsNullOrWhiteSpace(fileData.GuidName))
        {
            return Error(message: "图片不存在或已删除", state: 404);
        }

        string physicalPath = Path.Combine(hostingEnvironment.WebRootPath,
            fileData.GuidName.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(physicalPath))
        {
            return Error(message: "图片文件不存在", state: 404);
        }

        string downloadName = string.IsNullOrWhiteSpace(fileData.FileName)
            ? Path.GetFileName(physicalPath)
            : fileData.FileName;
        FileStream stream = new(physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return new FileStreamResult(stream, "application/octet-stream")
        {
            FileDownloadName = downloadName
        };
    }

    /// <summary>
    /// 删除图片（管理员，软删除）
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<IActionResult> RemovePictureAsync(Guid id)
    {
        FileData? fileData = await dBContext.FileDatas.AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (fileData is null)
        {
            return Warning(message: "图片不存在或已删除", data: new { id });
        }

        fileData.IsDeleted = true;
        fileData.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(fileData.GuidName))
        {
            string physicalPath = Path.Combine(hostingEnvironment.WebRootPath,
                fileData.GuidName.Replace('/', Path.DirectorySeparatorChar));
            try
            {
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }
            catch (IOException)
            {
                // 文件被占用时保留物理文件，数据库已软删除，不影响列表展示。
            }
        }

        return Success(message: "删除成功", data: new { id });
    }

    /// <summary>
    /// 允许的图片扩展名
    /// </summary>
    private static readonly HashSet<string> allowedPictureExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpeg", ".jpg", ".gif", ".webp", ".bmp"
    };
}
