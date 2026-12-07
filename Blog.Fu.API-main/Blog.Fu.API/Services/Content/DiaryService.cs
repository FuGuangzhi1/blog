namespace Blog.Fu.API.Services.API;
[NonController]

// 新增人：fgz
// 新增时间：2026-12-03 23:34
// 新增内容：日记模块接口。数据库已有 Diary 表，补齐公开列表/详情与后台增删改。
/// <summary>
/// 日记服务
/// </summary>
/// <param name="dBContext"></param>
public sealed partial class DiaryService(BlogDBContext dBContext) : IAutoApi
{
}
