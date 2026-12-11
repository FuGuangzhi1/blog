using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

namespace Blog.Fu.API.Services;

public sealed partial class DiaryService
{

    /// <summary>
    /// 新增日记（管理员）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> AddDiaryAsync(DiarySaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) && string.IsNullOrWhiteSpace(dto.Content))
        {
            return Error(message: "标题和内容不能同时为空", state: 400);
        }

        Diary diary = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            Title = dto.Title,
            Weather = dto.Weather,
            Mood = dto.Mood,
            Content = dto.Content
        };
        diary.InitDomainEntity();

        _ = await dBContext.Diaries.AddAsync(diary);
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "添加成功", data: new { id = diary.ID });
    }


    /// <summary>
    /// 编辑日记（管理员）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> EditDiaryAsync(DiarySaveDto dto)
    {
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            return Error(message: "日记 ID 不能为空", state: 400);
        }

        Diary? diary = await dBContext.Diaries
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == dto.ID && !x.IsDeleted);
        if (diary is null)
        {
            return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
        }

        diary.Title = dto.Title;
        diary.Weather = dto.Weather;
        diary.Mood = dto.Mood;
        diary.Content = dto.Content;
        diary.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "修改成功", data: new { id = diary.ID });
    }


    /// <summary>
    /// 删除日记（管理员，软删除）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> RemoveDiaryAsync(Guid id)
    {
        Diary? diary = await dBContext.Diaries
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (diary is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id = id });
        }

        diary.IsDeleted = true;
        diary.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { id = id });
    }


    /// <summary>
    /// 恢复已删除日记（管理员）
    /// </summary>
    /// <param name="id">日记 ID</param>
    /// <returns></returns>
    [Role("主角")]
    public async Task<IActionResult> RestoreDiaryAsync(Guid id)
    {
        Diary? diary = await dBContext.Diaries
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.IsDeleted);
        if (diary is null)
        {
            return Warning(message: "日记不存在或未被删除", data: new { id });
        }

        diary.IsDeleted = false;
        diary.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "恢复成功", data: new { id });
    }

}