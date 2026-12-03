using Microsoft.Data.SqlClient;

using System.Data;

namespace Blog.Fu.EFCore.Extension.DbBulk
{
    public class SqlServerBulk(DbContext context) : ISqlServerBulk
    {
        public void Insert(DataTable table)
        {
            ArgumentNullException.ThrowIfNull(table);

            //if (string.IsNullOrEmpty(table.TableName))
            //{
            //    throw new ArgumentNullException("DataTable的TableName属性不能为空");
            //}

            SqlConnection conn = (SqlConnection)context.Database.GetDbConnection();
            context.Database.OpenConnection();
            using SqlBulkCopy bulk = new(conn);
            bulk.DestinationTableName = table.TableName;
            foreach (DataColumn column in table.Columns)
            {
                _ = bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
            }
            bulk.WriteToServer(table);
        }

        public async Task InsertAsync(DataTable table)
        {
            ArgumentNullException.ThrowIfNull(table);

            //if (string.IsNullOrEmpty(table.TableName))
            //{
            //    throw new ArgumentNullException("DataTable的TableName属性不能为空");
            //}
            SqlConnection conn = (SqlConnection)context.Database.GetDbConnection();
            await conn.OpenAsync();
            using SqlBulkCopy bulk = new(conn);
            bulk.DestinationTableName = table.TableName;
            foreach (DataColumn column in table.Columns)
            {
                _ = bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
            }
            await bulk.WriteToServerAsync(table);
        }

        public void Insert<T>(IEnumerable<T> enumerable) where T : class
        {
            //获取主键
            IReadOnlyList<Microsoft.EntityFrameworkCore.Metadata.IProperty>? keys = context.Model.FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties;
            string? primaryKey = "";
            if (keys?.Count == 1)
            {
                primaryKey = keys[0].PropertyInfo?.Name;
            }
            using DataTable table = enumerable.ToDataTable(primaryKey);

            Insert(table);
            table.Clear();
            table.Dispose();
        }

        public async Task InsertAsync<T>(IEnumerable<T> enumerable) where T : class
        {
            //获取主键
            IReadOnlyList<Microsoft.EntityFrameworkCore.Metadata.IProperty>? keys = context.Model.FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties;
            string? primaryKey = "";
            if (keys?.Count == 1)
            {
                primaryKey = keys[0].PropertyInfo?.Name;
            }
            using DataTable table = enumerable.ToDataTable(primaryKey);
            await InsertAsync(table);
            table.Clear();
            table.Dispose();
        }

    }
}