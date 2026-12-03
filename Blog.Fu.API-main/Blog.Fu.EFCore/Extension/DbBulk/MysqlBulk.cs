using Microsoft.EntityFrameworkCore.Metadata;

//using MySqlConnector;

using System.Data;

namespace Blog.Fu.EFCore.Extension.DbBulk
{
    public class MysqlBulk(DbContext context) : IMysqlBulk
    {
        public void Insert(DataTable table)
        {
            string csv = table.CreateCsv();
            List<string> columns = [];
            foreach (DataColumn tableColumn in table.Columns)
            {
                columns.Add(tableColumn.ColumnName);
            }
            InsertCsv(csv, table.TableName, columns);
            table.Clear();
            table.Dispose();
        }

        public async Task InsertAsync(DataTable table)
        {
            string csv = table.CreateCsv();
            List<string> columns = [];
            foreach (DataColumn tableColumn in table.Columns)
            {
                columns.Add(tableColumn.ColumnName);
            }
            await InsertCsvAsync(csv, table.TableName, columns);
            table.Clear();
            table.Dispose();
        }

        public void Insert<T>(IEnumerable<T> enumerable) where T : class
        {
            Type type = typeof(T);
            string tableName = type.GetMappingName();
            List<EntityInfo> properties = type.GetMappingProperties();
            //获取主键
            IReadOnlyList<IProperty>? keys = context.Model.FindEntityType(type)?.FindPrimaryKey()?.Properties;
            string? primaryKey = "";
            if (keys?.Count == 1)
            {
                primaryKey = keys[0]?.PropertyInfo?.Name;
            }
            InsertCsv(enumerable.CreateCsv(primaryKey), tableName, properties.Select(x => x.FieldName).ToList());
        }

        public async Task InsertAsync<T>(IEnumerable<T> enumerable) where T : class
        {
            Type type = typeof(T);
            string tableName = type.GetMappingName();
            List<EntityInfo> properties = type.GetMappingProperties();
            //获取主键
            IReadOnlyList<IProperty>? keys = context.Model.FindEntityType(type)?.FindPrimaryKey()?.Properties;
            string? primaryKey = "";
            if (keys?.Count == 1)
            {
                primaryKey = keys[0].PropertyInfo?.Name;
            }
            await InsertCsvAsync(enumerable.CreateCsv(primaryKey), tableName, properties.Select(x => x.FieldName).ToList());
        }

        public async Task InsertAsync<T>(string csv, string tableName = "") where T : class
        {
            Type type = typeof(T);
            if (string.IsNullOrEmpty(tableName))
            {
                tableName = type.GetMappingName();
            }

            List<EntityInfo> properties = type.GetMappingProperties();

            await InsertCsvAsync(csv, tableName, properties.Select(x => x.FieldName).ToList());
        }

        private void InsertCsv(string csv, string tableName, List<string> columns)
        {
            return;
            //string fileName = Path.GetTempFileName();
            //File.WriteAllText(fileName, csv);
            //MySqlConnection? conn = context.Database.GetDbConnection() as MySqlConnection;
            //MySqlBulkLoader loader = new(conn!)
            //{
            //    FileName = fileName,
            //    Local = true,
            //    LineTerminator = Extension.IsWin() ? "\r\n" : "\n",
            //    FieldTerminator = ",",
            //    FieldQuotationCharacter = '"',
            //    EscapeCharacter = '"',
            //    TableName = tableName,
            //    CharacterSet = "UTF8"
            //};
            //loader.Columns.AddRange(columns);
            //_ = loader.Load();
        }
        private async Task InsertCsvAsync(string csv, string tableName, List<string> columns)
        {
            await Task.CompletedTask;
            //string fileName = Path.GetTempFileName();
            //await File.WriteAllTextAsync(fileName, csv);
            //MySqlConnection? conn = context.Database.GetDbConnection() as MySqlConnection;
            //MySqlBulkLoader loader = new(conn!)
            //{
            //    FileName = fileName,
            //    Local = true,
            //    LineTerminator = Extension.IsWin() ? "\r\n" : "\n",
            //    FieldTerminator = ",",
            //    TableName = tableName,
            //    FieldQuotationCharacter = '"',
            //    EscapeCharacter = '"',
            //    CharacterSet = "UTF8"
            //};
            //loader.Columns.AddRange(columns);
            //_ = await loader.LoadAsync();
        }
    }
}