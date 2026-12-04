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
                     DateTimeTest = SeedDataHelper.SeedTime,
                     StringTest = "帅哥1"
                 })
                 .Append(new TestTable
                 {
                     BoolTest = false,
                     IntTest = 2,
                     DateTimeTest = SeedDataHelper.SeedTime,
                     StringTest = "帅哥2"
                 })
                 .Append(new TestTable
                 {
                     BoolTest = false,
                     IntTest = 3,
                     DateTimeTest = SeedDataHelper.SeedTime,
                     StringTest = "帅哥3"
                 })
                 .Append(new TestTable
                 {
                     BoolTest = true,
                     IntTest = 4,
                     DateTimeTest = SeedDataHelper.SeedTime,
                     StringTest = "帅哥4"
                 })
                 .Append(new TestTable
                 {
                     BoolTest = true,
                     IntTest = 5,
                     DateTimeTest = SeedDataHelper.SeedTime,
                     StringTest = "帅哥5"
                 });
            // 修改人：fgz
            // 修改时间：2026-12-04 17:45
            // 修改内容：原来 5 条测试种子都用 Id(300)，EF Core 模型校验会报重复种子主键，
            //           导致所有查询 500；改为依次分配 300-304。
            int seedIndex = 300;
            testlist.MyForEach(x => x.InitSeed(SeedDataHelper.Id(seedIndex++)));
            _ = builder.Entity<TestTable>().HasData(testlist);
            return builder;
        }
    }
}
