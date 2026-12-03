using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Examinations;

namespace Blog.Fu.API.Services.API
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="dBContext"></param>
    /// <param name="httpContextAccessor"></param>
    /// <param name="webHostEnvironment"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
[Role("主角")]
    public sealed class QuestionLibraryService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    IWebHostEnvironment webHostEnvironment) : BaseAutoService<QuestionLibrary>(dBContext,
     httpContextAccessor,
     webHostEnvironment), IAutoApi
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
