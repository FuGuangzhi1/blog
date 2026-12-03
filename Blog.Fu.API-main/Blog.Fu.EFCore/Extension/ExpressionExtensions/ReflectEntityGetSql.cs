using Blog.Fu.Common.Helper.Linq;

using System.ComponentModel.DataAnnotations.Schema;

namespace Blog.Fu.EFCore.Extension.ExpressionExtensions;

public class ReflectEntityGetSql
{
    public static string GetDeleteSql<T>()
    {
        return $"DELETE FROM {GetTableName<T>()}  WHERE ";
    }

    public static string GetUpdateSql<T>(string setSql)
    {
        return $"UPDATE  {GetTableName<T>()} SET {setSql} WHERE ";
    }

    private static string GetTableName<T>()
    {
        Type type = typeof(T);
        string tableName = type.Name;
        type.GetCustomAttributes(true).MyForEach(t =>
        {
            if (t is TableAttribute attribute)
            {
                tableName = attribute.Name;
            }
        });
        return tableName;
    }
}
