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
    public sealed class QuestionLibraryService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : BaseAutoService<QuestionLibrary>(dBContext,
     httpContextAccessor), IAutoApi
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="questionLibraryD"></param>
        /// <returns></returns>
        public async Task<IActionResult> GetExamQuestionAndAnswerByQuestionLibraryD(Guid questionLibraryD)
        {
            var examQuestions = await base.dBContext.ExamQuestions.Where(e => e.QuestionLibraryID == questionLibraryD).ToListAsync();

            if (examQuestions is { Count: 0 }) throw new Exception("题库未设置题目");

            var answers = await base.dBContext.Answers.Where(e => examQuestions.Select(x => x.ID).Contains(e.ExamQuestionID)).ToListAsync();

            return Succee(data: new
            {
                examQuestions,
                answers
            });
        }
    }
}
