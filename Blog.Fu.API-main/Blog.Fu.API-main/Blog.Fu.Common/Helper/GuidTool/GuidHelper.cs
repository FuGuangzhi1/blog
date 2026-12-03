using Blog.Fu.Common.Extensions;

using SequentialGuid;

namespace Blog.Fu.Common.Helper.GuidTool
{
    public static class GuidHelper
    {
        public static Guid GetNewSqlGuid()
        {
            return SequentialSqlGuidGenerator.Instance.NewSqlGuid().Value;
        }

        public static Guid GetGuid()
        {
            return SequentialGuidGenerator.Instance.NewGuid();
        }

        /// <summary>
        /// Guid?
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Guid? ToGuidNull<T>(T value)
        {
            return value == null ? null : !Guid.TryParse(value.ToStringTrim(), out Guid result) ? null : result;
        }
    }
}
