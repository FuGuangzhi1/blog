using static Blog.Fu.API.Interfaces.ILogInterface;

namespace Blog.Fu.API.Services.Infrastructure;

/// <summary>
/// 
/// </summary>
/// <remarks>
/// 
/// </remarks>
/// <param name="DBContext"></param>
public sealed class LogService(BlogDBContext DBContext) : ILogInterface
{
    private BlogDBContext DBContext { get; } = DBContext;
    /// <summary>
    /// 写入日志 
    /// </summary>
    /// <param name="type">日志类型</param>
    /// <param name="Content">内容</param>
    /// <returns></returns>
    public async Task<int> WriteLogAsync(LogType type, string Content)
    {
        _ = await DBContext.DiaryRecords.AddAsync(new Entities.DomainModels.Log.DiaryRecord
        {
            Content = Content,
            DiaryRecordTypeID = await GetAsync(type.ToEnumDescription()),
        });
        return await DBContext.SaveChangesAsync();
    }
    private async Task<Guid?> GetAsync(string name)
    {
        return await DBContext.DataDictionaries
                          .Where(x => x.Value == name)
                          .Select(x => (Guid?)x.ID).FirstOrDefaultAsync();
    }
}
