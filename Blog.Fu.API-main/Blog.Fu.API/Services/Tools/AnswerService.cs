using Blog.Fu.Entities.DomainModels.Examinations;

namespace Blog.Fu.API.Services.API
{
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。
    /// <summary>
    /// 
    /// </summary>
    /// <param name="dBContext"></param>
    /// <param name="httpContextAccessor"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
    public sealed class AnswerService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : BaseAutoService<Answer>(dBContext,
     httpContextAccessor)
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="examQuestionID"></param>
        /// <returns></returns>
        public async Task<IActionResult> GetAnswerByExamQuestionID(Guid examQuestionID)
        {
            return Succee(await base.dBContext.Answers.Where(e => e.ExamQuestionID == examQuestionID).ToListAsync());
        }
    }
}
