using Blog.Fu.EFCore.Data.DefaultDataConfig;
using Blog.Fu.Entities.DomainModels.Demo;
using Blog.Fu.Entities.DtoModels.Demo;

namespace Blog.Fu.API.Services.Demo;

// 新增人：fgz
// 新增时间：2026-12-08 09:45
// 新增内容：功能演示服务，作为后续业务模块的参考实现：
//           1) Controller 只做参数/路由，业务逻辑在 Service；
//           2) DTO 与实体分离；3) 统一 Success/Warning/Error；
//           4) 软删除、分页、审计字段由基础设施统一处理；5) 上传做大小/扩展名/路径校验。
public sealed class DemoItemService(BlogDBContext dbContext, IWebHostEnvironment environment)
{
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".pdf", ".txt", ".md", ".zip" };
    private const long MaxUploadBytes = 5 * 1024 * 1024;

    public async Task<IActionResult> GetListAsync(int page = 1, int size = 10, string? keyword = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 50);

        IQueryable<DemoItem> query = dbContext.DemoItems.AsNoTracking().Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x =>
                (x.Title != null && x.Title.Contains(key))
                || (x.Content != null && x.Content.Contains(key)));
        }

        int total = await query.CountAsync();
        List<DemoItemDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new DemoItemDto
            {
                ID = x.ID,
                Title = x.Title,
                Content = x.Content,
                IsEnabled = x.IsEnabled,
                AttachmentUrl = x.AttachmentUrl,
                AttachmentName = x.AttachmentName,
                CreateTime = x.CreateTime,
                UpdateTime = x.UpdateTime
            })
            .ToListAsync();

        return Success(data: new { total, items }, total: total);
    }

    public async Task<IActionResult> GetAsync(Guid id)
    {
        DemoItem? item = await dbContext.DemoItems.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (item is null)
        {
            return Error(message: "演示数据不存在或已删除", state: 404);
        }

        return Success(data: ToDto(item));
    }

    public async Task<IActionResult> CreateAsync(DemoItemSaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return Warning(message: "标题不能为空");
        }

        DemoItem item = new()
        {
            Title = dto.Title.Trim(),
            Content = dto.Content?.Trim(),
            IsEnabled = dto.IsEnabled,
            AttachmentUrl = dto.AttachmentUrl,
            AttachmentName = dto.AttachmentName
        };
        item.InitDomainEntity();
        _ = await dbContext.DemoItems.AddAsync(item);
        _ = await dbContext.SaveChangesAsync();
        return Success(message: "添加成功", data: new { id = item.ID });
    }

    public async Task<IActionResult> UpdateAsync(Guid id, DemoItemSaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return Warning(message: "标题不能为空");
        }

        DemoItem? item = await dbContext.DemoItems.AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (item is null)
        {
            return Error(message: "演示数据不存在或已删除", state: 404);
        }

        item.Title = dto.Title.Trim();
        item.Content = dto.Content?.Trim();
        item.IsEnabled = dto.IsEnabled;
        item.AttachmentUrl = dto.AttachmentUrl;
        item.AttachmentName = dto.AttachmentName;
        item.UpdateTime = DateTime.Now;
        _ = await dbContext.SaveChangesAsync();
        return Success(message: "修改成功", data: new { id = item.ID });
    }

    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        DemoItem? item = await dbContext.DemoItems.AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (item is null)
        {
            return Error(message: "演示数据不存在或已删除", state: 404);
        }

        item.IsDeleted = true;
        item.UpdateTime = DateTime.Now;
        _ = await dbContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { id });
    }

    public async Task<IActionResult> UploadAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            return Warning(message: "请上传文件");
        }
        if (file.Length > MaxUploadBytes)
        {
            return Warning(message: "文件大小不能超过 5MB");
        }

        string extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(extension))
        {
            return Warning(message: "不支持的文件类型");
        }

        string root = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        string relativeDirectory = Path.Combine("demo", DateTime.Now.ToString("yyyyMMdd"));
        string directory = Path.Combine(root, relativeDirectory);
        _ = Directory.CreateDirectory(directory);

        string storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        string fullPath = Path.Combine(directory, storedName);
        await using (FileStream stream = new(fullPath, FileMode.CreateNew))
        {
            await file.CopyToAsync(stream);
        }

        string url = "/" + Path.Combine(relativeDirectory, storedName).Replace('\\', '/');
        return Success(message: "上传成功", data: new DemoUploadResult
        {
            Url = url,
            FileName = Path.GetFileName(file.FileName),
            Size = file.Length
        });
    }

    private static DemoItemDto ToDto(DemoItem item)
    {
        return new DemoItemDto
        {
            ID = item.ID,
            Title = item.Title,
            Content = item.Content,
            IsEnabled = item.IsEnabled,
            AttachmentUrl = item.AttachmentUrl,
            AttachmentName = item.AttachmentName,
            CreateTime = item.CreateTime,
            UpdateTime = item.UpdateTime
        };
    }
}
