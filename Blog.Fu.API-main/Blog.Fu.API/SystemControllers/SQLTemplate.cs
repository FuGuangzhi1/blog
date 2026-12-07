namespace Blog.Fu.API.SystemControllers;
[NonController]

/// <summary>
/// 
/// </summary>
[Anonymity]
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

