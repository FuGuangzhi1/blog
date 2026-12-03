using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.EFCore.Data.DefautDataConfig;
using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.EFCore.Data.Test
{
    public static class TestTableClass
    {
        /// <summary>
        /// 添加测试数据
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static ModelBuilder AddTestData(this ModelBuilder builder)
        {
            IEnumerable<TestTable> testlist = Enumerable.Empty<TestTable>()
                 .Append(new TestTable
                 {
                     BoolTest = true,
                     IntTest = 1,
                     DateTimeTest = DateTime.Now,
                     StringTest = "帅哥1"
                 })
                 .Append(new TestTable
                 {
                     BoolTest = false,
                     IntTest = 2,
                     DateTimeTest = DateTime.Now,
                     StringTest = "帅哥2"
                 })
                 .Append(new TestTable
                 {
                     BoolTest = false,
                     IntTest = 3,
                     DateTimeTest = DateTime.Now,
                     StringTest = "帅哥3"
                 })
                 .Append(new TestTable
                 {
                     BoolTest = true,
                     IntTest = 4,
                     DateTimeTest = DateTime.Now,
                     StringTest = "帅哥4"
                 })
                 .Append(new TestTable
                 {
                     BoolTest = true,
                     IntTest = 5,
                     DateTimeTest = DateTime.Now,
                     StringTest = "帅哥5"
                 });
            testlist.MyForEach(x => x.InitDomainEntity(true));
            _ = builder.Entity<TestTable>().HasData(testlist);
            return builder;
        }
    }
}
