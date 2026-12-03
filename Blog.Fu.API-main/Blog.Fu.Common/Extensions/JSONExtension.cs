using Blog.Fu.Common.Extensions.Attributes;
using Blog.Fu.Common.Helper.Linq;

using System.Data;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace Blog.Fu.Common.Extensions
{
    /// <summary>
    /// JSON 扩展方法
    /// </summary>
    public static partial class Extensions
    {
        private static readonly JsonSerializerOptions optionsReferenceLoopHandling = new()
        {
            ReferenceHandler = ReferenceHandler.Preserve,
            WriteIndented = true
        };
        private static readonly JsonSerializerOptions optionsPropertyNameCaseInsensitive = new()
        {
            PropertyNameCaseInsensitive = true
        };
        private static readonly JsonSerializerOptions optionsHtml = new()
        {
            PropertyNameCaseInsensitive = true
        };
        private static readonly JsonSerializerOptions optionsNoHtml = new()
        {
            PropertyNameCaseInsensitive = true
        };
        /// <summary>
        /// 将对象转换为 JSON 字符串，忽略循环引用
        /// </summary>
        /// <param name="object">要转换的对象</param>
        /// <returns>JSON 字符串</returns>
        public static string ToJSONReferenceLoopHandling(this object @object)
        {

            string json = JsonSerializer.Serialize(@object, optionsReferenceLoopHandling);
            return json;
        }

        /// <summary>
        /// 将对象转换为 JSON 字符串，循环引用不被忽略，汉字转换为 ASCII
        /// </summary>
        /// <param name="object">要转换的对象</param>
        /// <returns>JSON 字符串</returns>
        public static string ToJSONASCII(this object @object)
        {
            return JsonSerializer.Serialize(@object);
        }

        /// <summary>
        /// 将对象转换为 JSON 字符串，循环引用不被忽略，汉字保持不变 不忽略 HTML 转义
        /// </summary>
        /// <param name="object">要转换的对象</param>
        /// <returns>JSON 字符串</returns>
        public static string ToJSONHtml(this object @object)
        {
            try
            {
                string json = JsonSerializer.Serialize(@object, optionsHtml);
                return json;
            }
            catch (Exception)
            {
                return "";
            }
        }
        /// <summary>
        /// 将对象转换为 JSON 字符串，循环引用不被忽略，汉字保持不变 忽略 HTML 转义
        /// </summary>
        /// <param name="object">要转换的对象</param>
        /// <param name="isHtml">是否</param>
        /// <returns>JSON 字符串</returns>
        public static string ToJSONNoHtml(this object @object)
        {
            try
            {
                string json = JsonSerializer.Serialize(@object, optionsNoHtml);
                return json;
            }
            catch (Exception)
            {
                return "";
            }
        }
        /// <summary>
        /// 将 JSON 字符串转换为指定类型的对象
        /// </summary>
        /// <typeparam name="T">目标对象的类型</typeparam>
        /// <param name="jsonString">JSON 字符串</param>
        /// <returns>转换后的对象</returns>
        public static T? ToObject<T>(this string jsonString)
        {
            try
            {
                return JsonSerializer.Deserialize<T>(jsonString);
            }
            catch (Exception)
            {
                return default;
            }
        }

        /// <summary>
        /// 将 JSON 字符串转换为指定类型的对象，如果转换失败，则返回默认值
        /// </summary>
        /// <typeparam name="T">目标对象的类型</typeparam>
        /// <param name="jsonString">JSON 字符串</param>
        /// <param name="defaultValue">转换失败时的默认值</param>
        /// <returns>转换后的对象</returns>
        public static T ToObject<T>(this string jsonString, T defaultValue)
        {
            return jsonString.ToObject<T>() ?? defaultValue;
        }

        /// <summary>
        /// 将 JSON 字符串转换为指定类型的对象，忽略属性名的大小写
        /// </summary>
        /// <typeparam name="T">目标对象的类型</typeparam>
        /// <param name="jsonString">JSON 字符串</param>
        /// <returns>转换后的对象</returns>
        public static T? ToObjectPropertyNameCaseInsensitive<T>(this string jsonString)
        {
            return JsonSerializer.Deserialize<T>(jsonString, optionsPropertyNameCaseInsensitive);
        }

        /// <summary>
        /// 从对象中移除带有 NotMapped 属性的属性
        /// </summary>
        /// <param name="entity">要处理的对象</param>
        /// <returns>移除属性后的对象</returns>
        public static object? RemoveProperty(this object? entity)
        {
            if (entity is null)
            {
                return entity;
            }

            Utf8JsonReader node = new(entity.ToJSONASCII().ToBytes());
            JsonNode? jObject = JsonNode.Parse(ref node);
            Type type = entity.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            properties.MyForEach(property =>
            {
                property.CustomAttributes.MyForEach(notMapped =>
                {
                    if (notMapped.AttributeType.Name == nameof(MyNotMappedAttribute))
                    {
                        _ = (jObject?.AsObject().Remove(property.Name));
                    }
                });
            });

            return jObject;
        }

        /// <summary>
        /// 将 DataTable 转换为 JSON 字符串
        /// </summary>
        /// <param name="table">要转换的 DataTable</param>
        /// <param name="isException">是否抛出异常，如果为 true 且 DataTable 为 null，则抛出 ArgumentNullException</param>
        /// <returns>转换后的 JSON 字符串</returns>
        /// <exception cref="ArgumentNullException">当 isException 为 true 且 DataTable 为 null 时抛出</exception>
        public static string DataTableToJSON(this DataTable table, bool isException = true)
        {
            if (table is null && isException)
            {
                throw new ArgumentNullException(nameof(table));
            }

            if (table is null)
            {
                return "";
            }

            StringBuilder jsonString = new();
            if (table.Rows.Count > 0)
            {
                jsonString.Append('[');
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    jsonString.Append('{');
                    for (int j = 0; j < table.Columns.Count; j++)
                    {
                        if (j < table.Columns.Count - 1)
                        {
                            jsonString.Append($"\"{table.Columns[j].ColumnName}\":\"{table.Rows[i][j]}\",");
                        }
                        else if (j == table.Columns.Count - 1)
                        {
                            jsonString.Append($"\"{table.Columns[j].ColumnName}\":\"{table.Rows[i][j]}\"");
                        }
                    }
                    jsonString.Append(i == table.Rows.Count - 1 ? '}' : "},");
                }
                jsonString.Append(']');
            }
            return jsonString.ToString();
        }

        /// <summary>
        /// 将一组 DataTable 转换为 JSON 字符串序列
        /// </summary>
        /// <param name="tables">要转换的 DataTable 集合</param>
        /// <returns>转换后的 JSON 字符串序列</returns>
        public static IEnumerable<string> DataTablesToJson(this IEnumerable<DataTable> tables)
        {
            foreach (DataTable table in tables)
            {
                yield return table.DataTableToJSON(false);
            }
        }

        /// <summary>
        /// 将 DataSet 中的所有 DataTable 转换为 JSON 字符串序列
        /// </summary>
        /// <param name="tables">要转换的 DataSet</param>
        /// <returns>转换后的 JSON 字符串序列</returns>
        public static IEnumerable<string> DataTablesToJson(this DataSet tables)
        {
            foreach (DataTable table in tables.Tables)
            {
                yield return table.DataTableToJSON(false);
            }
        }
    }
}