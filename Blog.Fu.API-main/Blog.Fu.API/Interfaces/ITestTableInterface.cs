using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.API.Interfaces;
/// <summary>
///  TestTable abstract CURD
/// </summary>
public interface ITestTableInterface : IBaseAutoService<TestTable>
{
    /// <summary>
    /// Sql where format case
    /// </summary>
    /// <returns></returns>
    public dynamic SqlWhereTemplate(bool isJson = false);
}

