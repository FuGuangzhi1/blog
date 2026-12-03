using System.Reflection;

using WeShare.PropertyWrapper;

namespace Blog.Fu.EFCore.Extension.DbBulk
{
    public class EntityInfo
    {
        public required PropertyInfo PropertyInfo { get; set; }

        public required string FieldName { get; set; }

        public IGetValue? GetMethod { get; set; }
        public object? Get(object? obj)
        {
            return GetMethod?.Get(obj);
        }
    }
}