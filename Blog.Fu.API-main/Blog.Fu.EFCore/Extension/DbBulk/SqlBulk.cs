using Microsoft.Extensions.DependencyInjection;

using System.Data;

namespace Blog.Fu.EFCore.Extension.DbBulk
{
    public class SqlBulk(DbContext context, IServiceProvider provider) : ISqlBulk
    {
        private readonly ISqlBulk _bulk =
            //context.Database.IsMySql()
            false
                ? provider.GetService<IMysqlBulk>()!
                : context.Database.IsSqlServer() ? (ISqlBulk)provider.GetService<ISqlServerBulk>()! : throw new Exception();

        public void Insert(DataTable table)
        {
            _bulk.Insert(table);
        }

        public async Task InsertAsync(DataTable table)
        {
            await _bulk.InsertAsync(table);
        }

        public void Insert<T>(IEnumerable<T> enumerable) where T : class
        {
            _bulk.Insert(enumerable);
        }

        public async Task InsertAsync<T>(IEnumerable<T> enumerable) where T : class
        {
            await _bulk.InsertAsync(enumerable);
        }

    }
}