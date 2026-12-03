using Blog.Fu.Entities.DomainModels.Log;


namespace Blog.Fu.API.Services.API;
/// <summary>
/// DiaryRecord service CURD
/// </summary>
/// <remarks>
/// Constructor，Inversion of control the container dependency injection need object
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
/// <param name="webHostEnvironment"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
[Role("主角")]
public sealed class DiaryRecordService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    IWebHostEnvironment webHostEnvironment) : BaseAutoService<DiaryRecord>(dBContext, httpContextAccessor,
     webHostEnvironment), IDiaryRecordInterface
{
}
