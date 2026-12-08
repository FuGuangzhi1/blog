namespace Blog.Fu.API.SystemControllers;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// 
/// </summary>
public sealed class SQLTemplate : IAutoApi
{
    /// <summary>
    /// GetSQLTemplate
    /// </summary>
    /// <param name="storedProcedureName"></param>
    /// <param name="option"></param>
    /// <returns></returns>
    public string GetSQL(string? storedProcedureName, string? option)
    {
        return @$" IF(@Option='{option}')
	           BEGIN
               BEGIN TRY 
	           BEGIN TRAN

	           COMMIT TRAN
	           END TRY
	           BEGIN CATCH
	           ROLLBACK
	           INSERT INTO DBO.TB_System_Exception(SysID,ExceptionNum,ExceptionMessage,ProcedureName,Options,Creater)
	           VALUES(@SysID,-ABS(ERROR_NUMBER()),ERROR_MESSAGE(),'{storedProcedureName}',@Option,@Creater)
	           SELECT @Po_Number='0',@Po_Messager='数据异常，请重新操作，再出现此情况请联系管理员！'
	           END CATCH
               END";
    }
}

