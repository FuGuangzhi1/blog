namespace Blog.Fu.API.SystemControllers;
[NonController]

/// <summary>
/// 
/// </summary>
[Anonymity]
public sealed class JSONToLinqController : IAutoApi
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult GetSQLWhere()
    {
        return IAutoApi.QuerySuccessTip(typeof(OperatorEnum)
            .GetFields()
            .Where(x => x.Name != "value__")
            .Select(x => new SelectData
            {
                Id = x.Name,
                Value = (Attribute.GetCustomAttribute(x, typeof(DescriptionAttribute), false) as DescriptionAttribute)?.Description
            }), 0);
    }
}

