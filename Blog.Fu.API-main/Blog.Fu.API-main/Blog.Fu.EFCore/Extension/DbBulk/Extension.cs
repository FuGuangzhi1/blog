using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

using WeShare.PropertyWrapper;

namespace Blog.Fu.EFCore.Extension.DbBulk
{
    public static class Extension
    {
        /// <summary>
        /// 获取实体影射的表名
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetMappingName(this Type type)
        {
            string key = $"batch{type.FullName}";

            string? tableName = CacheService.Get(key);
            if (string.IsNullOrEmpty(tableName))
            {
                TableAttribute? tableAttr = type.GetCustomAttribute<TableAttribute>();
                tableName = tableAttr != null ? tableAttr.Name : type.Name;
                CacheService.Add(key, tableName);
            }
            return tableName;
        }

        public static List<EntityInfo> GetMappingProperties(this Type type)
        {
            string key = $"ICH.King.DbBulk{type.Name}";
            List<EntityInfo>? list = CacheService.Get<List<EntityInfo>>(key);
            if (list == null)
            {
                list = [];
                foreach (PropertyInfo propertyInfo in type.GetProperties())
                {
                    if (!propertyInfo.PropertyType.IsValueType &&
                        propertyInfo.PropertyType.Name != "Nullable`1" && propertyInfo.PropertyType != typeof(string))
                    {
                        continue;
                    }

                    EntityInfo temp = new()
                    {
                        PropertyInfo = propertyInfo,
                        FieldName = propertyInfo.Name
                    };
                    ColumnAttribute? attr = propertyInfo.GetCustomAttribute<ColumnAttribute>();
                    if (attr != null)
                    {
                        temp.FieldName = attr.Name!;
                    }
                    temp.GetMethod = propertyInfo.CreateGetter();
                    list.Add(temp);
                }
                CacheService.Add(key, list);
            }

            return list;
        }

        /// <summary>
        /// 创建cvs字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entities"></param>
        /// <param name="primaryKey"></param>
        /// <returns></returns>
        public static string CreateCsv<T>(this IEnumerable<T> entities, string? primaryKey = "")
        {
            StringBuilder sb = new();
            EntityInfo[] properties = [.. typeof(T).GetMappingProperties()];
            foreach (T? entity in entities)
            {
                for (int i = 0; i < properties.Length; i++)
                {
                    EntityInfo ele = properties[i];
                    if (i != 0)
                    {
                        _ = sb.Append(',');
                    }

                    object? value = ele.Get(entity);
                    if (ele.PropertyInfo.PropertyType.Name == "Nullable`1")
                    {
                        if (ele.PropertyInfo.PropertyType.GenericTypeArguments[0] == typeof(DateTime))
                        {
                            _ = value == null ? sb.Append("NULL") : sb.Append(Convert.ToDateTime(value).ToString("yyyy-MM-dd HH:mm:ss"));
                            continue;
                        }
                    }

                    if (ele.PropertyInfo.PropertyType == typeof(DateTime))
                    {
                        _ = sb.Append(Convert.ToDateTime(value).ToString("yyyy-MM-dd HH:mm:ss"));
                        continue;
                    }
                    //如果是主键&&string类型，且值不为空
                    if (ele.FieldName == primaryKey && ele.PropertyInfo.PropertyType == typeof(string))
                    {
                        _ = sb.Append(Guid.NewGuid().ToString());
                        continue;
                    }
                    if (value == null)
                    {
                        continue;
                    }
                    if (ele.PropertyInfo.PropertyType == typeof(string))
                    {
                        string vStr = value.ToString()!;
                        if (vStr.Contains('"'))
                        {
                            vStr = vStr.Replace("\"", "\"\"");
                        }
                        if (vStr.Contains(',') || vStr.Contains("\r\n") || vStr.Contains('\n'))
                        {
                            vStr = $"\"{vStr}\"";
                        }
                        _ = sb.Append(vStr);
                    }
                    else
                    {
                        _ = sb.Append(value);
                    }
                }
                _ = sb.Append(IsWin() ? "\r\n" : "\n");
                //sb.AppendLine();
            }

            return sb.ToString();
        }

        public static bool IsWin()
        {
            return RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        }

        public static string CreateCsv(this DataTable table)
        {
            StringBuilder sb = new();
            DataColumn colum;
            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    colum = table.Columns[i];
                    if (i != 0)
                    {
                        _ = sb.Append(',');
                    }

                    if (colum.DataType == typeof(string))
                    {
                        string vStr = row[colum].ToString()!;
                        if (vStr.Contains('"'))
                        {
                            vStr = vStr.Replace("\"", "\"\"");
                        }
                        if (vStr.Contains(',') || vStr.Contains("\r\n") || vStr.Contains('\n'))
                        {
                            vStr = $"\"{vStr}\"";
                        }
                        _ = sb.Append(vStr);
                    }
                    else
                    {
                        _ = sb.Append(row[colum]);
                    }
                }
                _ = sb.Append(IsWin() ? "\r\n" : "\n");
            }
            return sb.ToString();
        }


        public static DataTable ToDataTable<T>(this IEnumerable<T> list, string? primaryKey = "")
        {
            Type type = typeof(T);
            //获取实体映射的表名
            string mappingName = type.GetMappingName();
            DataTable dt = new(mappingName);
            //获取实体映射的属性列表
            List<EntityInfo> columns = type.GetMappingProperties();
            dt.Columns.AddRange(columns.Select(x => new DataColumn(x.FieldName)).ToArray());
            foreach (T? data in list)
            {
                DataRow row = dt.NewRow();
                foreach (EntityInfo entityInfo in columns)
                {
                    object? value = entityInfo.Get(data);
                    row[entityInfo.FieldName] = primaryKey == entityInfo.FieldName && entityInfo.PropertyInfo.PropertyType == typeof(string)
                        ? value ?? Guid.NewGuid().ToString()
                        : value;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }


    }
}