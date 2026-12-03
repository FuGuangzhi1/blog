using Blog.Fu.Common.Helper.Excel.Attributes;
using Blog.Fu.Common.Helper.Excel.Extensions;
using Blog.Fu.EFCore.Dapper;
using Blog.Fu.EFCore.Extension;
using Blog.Fu.Entities.DomainModels;

using Microsoft.EntityFrameworkCore;

using System;
using System.Diagnostics;
using System.Linq.Dynamic.Core;

namespace Blog.Fu.API.Services.API;

/// <remarks>
/// Constructor，Inversion of control the container dependency injection need object
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
/// <param name="webHostEnvironment"></param>
// 修改人：fgz
// 修改时间：2026-12-03 17:50
// 修改内容：此类是测试/演示接口，原来 [Anonymity] 允许匿名调用，任何公网用户都能写库；
//           改为需要“主角”角色，并删除会回读 appsettings.json 的 HighConcurrencyTest 接口。
[Role("主角")]
public sealed class TestTableService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    IWebHostEnvironment webHostEnvironment) : BaseAutoService<TestTable>(dBContext,
     httpContextAccessor,
     webHostEnvironment), ITestTableInterface
{
    /// <summary>
    /// Sql where format case
    /// </summary>
    /// <returns></returns>
    public dynamic SqlWhereTemplate(bool isJson = false)
    {
        SqlWhere<TestTable> sqlWhere = new()
        {
            Where = new DefaultSQLWhere
            {
                CurrentPage = 1,
                PageSize = 10,
                OrderByName = " CreateTime desc ",
                SelectName = null
            },
            QueryEntities = Enumerable.Empty<QueryEntity>().Append(
             new QueryEntity
             {
                 Key = "IntTest",
                 LogicalOperator = "OR",
                 Operator = "Equals",
                 Value = "1"
             }).Append(
            new QueryEntity
            {
                Key = "StringTest",
                LogicalOperator = "OR",
                Operator = "Equals",
                Value = "帅哥1"
            })

        };
        string message = @"CurrentPage:为当前页，PageSize：页显示数据，OrderByName:排序（列名 asc|desc）， Key:字段名字,LogicalOperator条件连接关系支持OR AND，Value：字段值，Operator：操作符 Equals（=）、NotEqual（<>）...";
        return isJson ? sqlWhere.ToJSONNoHtml() : Succee(data: sqlWhere, message: message);
    }

    // 修改人：fgz
    // 修改时间：2026-12-03 17:51
    // 修改内容：删除 HighConcurrencyTest，它会把 appsettings.json（含数据库/邮箱/JWT 密钥）原样返回给调用方。
    /// <summary>
    /// JSON
    /// </summary>
    /// <returns></returns>
    public IActionResult JSON()
    {
        string data = new { name = "名字", age = 18 }.ToJSONNoHtml();
        return Succee(data.ToObject<dynamic>());
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> EFTest()
    {

        var data = await dBContext.TestTables.Select(x => new { x.CreateTime, x.StringTest })
            .GroupBy(x => new { x.StringTest })
            .Select(x =>
          new
          {
              CreateTime = x.Select(arg => arg.CreateTime).OrderByDescending(dateTime => dateTime)
              .FirstOrDefault(),
              name = x.Key.StringTest
          }).ToListAsync();
        return Succee(data);

    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> EFTestSelect()
    {

        List<TestTable> data = await dBContext.TestTables.Where(x => Enumerable.Empty<string>().Append("帅哥")
        .Append("小小").Any(y => y.EndsWith(x.StringTest ?? ""))).ToListAsync();
        return Succee(data);

    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> EFTestTransactionAsync()
    {

        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction t = dBContext.Database.BeginTransaction();
        _ = await dBContext.Set<TestTable>()
             .Where(x => x.IntTest.Equals(1))
             .ExecuteDeleteAsync();
        _ = await dBContext.Set<TestTable>().BatchDelete(x => x.IntTest <= 1);
        await t.RollbackAsync();


        var a = dBContext.Set<TestTable>().Where(x => dBContext.Set<TestTable>().Any(y => x.StringTest == y.StringTest));


        return Succee();

    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult A()
    {
        //var db = dBContext.Database.GetDbConnection();
        var a = new TestTable();
        dBContext.Update(a);
        Console.WriteLine(dBContext.Entry(a).State);
        return default!;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult B()
    {

        var a = dBContext.Set<TestTable>().Select(x => new { x.BoolTest, x.CreateTime, x.StringTest }).ToArray();

        var b = dBContext.Set<TestTable>().Where(x => a.AsEnumerable().Any(y => x.StringTest == y.StringTest || x.CreateTime == y.CreateTime));


        return Succee(b);

    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult C()
    {

        var a = dBContext.Set<TestTable>().ToArray(); ;

        var b = dBContext.Set<TestTable>().Where(x => a.Select(x => x.StringTest).Contains(x.StringTest));


        return Succee(b);

    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public object ObjectTest()
    {
        return Enumerable.Range(1, 1000).Select(_ => new TestTable { });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public dynamic DynamicTest()
    {
        return Enumerable.Range(1, 1000).Select(x => new TestTable { });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IEnumerable<TestTable> TTest()
    {
        return Enumerable.Range(1, 1000).Select(x => new TestTable { });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="jsonWhere"></param>
    /// <returns></returns>
    public dynamic DynamicQuery(string? jsonWhere)
    {
        jsonWhere ??= "{\"QueryEntities\":[{\"Key\":\"IntTest\",\"Value\":\"1\",\"Operator\":\"GreaterEqual\",\"LogicalOperator\":\"OR\"}],\"Where\":{\"PageSize\":10,\"CurrentPage\":1,\"IsDesc\":true}}";
        (System.Linq.Expressions.Expression<Func<TestTable, bool>> predicate, DefaultSQLWhere sQLWhere) = jsonWhere.JsonToSqlWhere<TestTable>();
        return dBContext.Set<TestTable>()
             .Where(predicate: predicate)
             .ToPage(sQLWhere: sQLWhere)
             .Select("new (IntTest,StringTest)");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public dynamic? GetExcelCustom()
    {
        string excelDataString = "\"[\\r\\n  {\\r\\n    \\\"ID\\\": 1139,\\r\\n    \\\"Name\\\": \\\"黔粤项目\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1028,\\r\\n    \\\"Name\\\": \\\"运单管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1029,\\r\\n    \\\"Name\\\": \\\"派单管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1185,\\r\\n    \\\"Name\\\": \\\"自营车管控\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1287,\\r\\n    \\\"Name\\\": \\\"订车管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1036,\\r\\n    \\\"Name\\\": \\\"中转仓管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1039,\\r\\n    \\\"Name\\\": \\\"追踪监控\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1044,\\r\\n    \\\"Name\\\": \\\"回单管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1283,\\r\\n    \\\"Name\\\": \\\"工单管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1048,\\r\\n    \\\"Name\\\": \\\"应收结算\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1052,\\r\\n    \\\"Name\\\": \\\"应付结算\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1177,\\r\\n    \\\"Name\\\": \\\"资金管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1236,\\r\\n    \\\"Name\\\": \\\"仓储管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1094,\\r\\n    \\\"Name\\\": \\\"审批管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1058,\\r\\n    \\\"Name\\\": \\\"报表管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1017,\\r\\n    \\\"Name\\\": \\\"基础资料\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1013,\\r\\n    \\\"Name\\\": \\\"系统管理\\\",\\r\\n    \\\"PID\\\": 0\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1246,\\r\\n    \\\"Name\\\": \\\"异常提醒设置\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1000,\\r\\n    \\\"Name\\\": \\\"菜单管理\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1016,\\r\\n    \\\"Name\\\": \\\"访问分组\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1015,\\r\\n    \\\"Name\\\": \\\"用户管理\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1268,\\r\\n    \\\"Name\\\": \\\"组织架构\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1002,\\r\\n    \\\"Name\\\": \\\"参数设置\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1221,\\r\\n    \\\"Name\\\": \\\"金蝶对接管理\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1065,\\r\\n    \\\"Name\\\": \\\"审批流程管理\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1232,\\r\\n    \\\"Name\\\": \\\"项目流程管理\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1258,\\r\\n    \\\"Name\\\": \\\"审批流程管理(新)\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1128,\\r\\n    \\\"Name\\\": \\\"关帐设置\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1091,\\r\\n    \\\"Name\\\": \\\"打印机设置\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1211,\\r\\n    \\\"Name\\\": \\\"GPS平台管理\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1164,\\r\\n    \\\"Name\\\": \\\"大屏数据\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1066,\\r\\n    \\\"Name\\\": \\\"审批角色管理\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1118,\\r\\n    \\\"Name\\\": \\\"伤心日志\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1205,\\r\\n    \\\"Name\\\": \\\"回单识别上传程序下载\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1200,\\r\\n    \\\"Name\\\": \\\"运单状态模板\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1161,\\r\\n    \\\"Name\\\": \\\"任务调度管理\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1156,\\r\\n    \\\"Name\\\": \\\"员工生日祝福设置\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1207,\\r\\n    \\\"Name\\\": \\\"TMS API请求日志\\\",\\r\\n    \\\"PID\\\": 1013\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1194,\\r\\n    \\\"Name\\\": \\\"客户邮件配置\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1022,\\r\\n    \\\"Name\\\": \\\"客户资料管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1134,\\r\\n    \\\"Name\\\": \\\"客户合同管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1026,\\r\\n    \\\"Name\\\": \\\"客户路线管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1027,\\r\\n    \\\"Name\\\": \\\"客户报价管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1135,\\r\\n    \\\"Name\\\": \\\"客户分包管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1062,\\r\\n    \\\"Name\\\": \\\"客户登录管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1023,\\r\\n    \\\"Name\\\": \\\"承运商管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1202,\\r\\n    \\\"Name\\\": \\\"承运商合同管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1247,\\r\\n    \\\"Name\\\": \\\"承运商路线报价\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1225,\\r\\n    \\\"Name\\\": \\\"承运商报价管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1019,\\r\\n    \\\"Name\\\": \\\"车辆管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1018,\\r\\n    \\\"Name\\\": \\\"公用资料\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1024,\\r\\n    \\\"Name\\\": \\\"中转仓管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1181,\\r\\n    \\\"Name\\\": \\\"电子围栏管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1119,\\r\\n    \\\"Name\\\": \\\"结算账户\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1167,\\r\\n    \\\"Name\\\": \\\"汇率管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1176,\\r\\n    \\\"Name\\\": \\\"GPS管理\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1199,\\r\\n    \\\"Name\\\": \\\"及时率考核设置\\\",\\r\\n    \\\"PID\\\": 1017\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1170,\\r\\n    \\\"Name\\\": \\\"DHL订单\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1160,\\r\\n    \\\"Name\\\": \\\"大联大订单\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1166,\\r\\n    \\\"Name\\\": \\\"中越运单\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1035,\\r\\n    \\\"Name\\\": \\\"运单管理\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1223,\\r\\n    \\\"Name\\\": \\\"准时达运单\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1219,\\r\\n    \\\"Name\\\": \\\"订单电子围栏\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1245,\\r\\n    \\\"Name\\\": \\\"爱旭运单\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1224,\\r\\n    \\\"Name\\\": \\\"轨迹管理\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1248,\\r\\n    \\\"Name\\\": \\\"订单电子围栏(凯通倒短)\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1249,\\r\\n    \\\"Name\\\": \\\"监控看板(凯通倒短)\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1168,\\r\\n    \\\"Name\\\": \\\"大联大回传时效\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1063,\\r\\n    \\\"Name\\\": \\\"其它收入\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1114,\\r\\n    \\\"Name\\\": \\\"异常管理\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1138,\\r\\n    \\\"Name\\\": \\\"运单修改统计表\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1269,\\r\\n    \\\"Name\\\": \\\"分包运单导入\\\",\\r\\n    \\\"PID\\\": 1028\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1069,\\r\\n    \\\"Name\\\": \\\"调度看板\\\",\\r\\n    \\\"PID\\\": 1029\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1204,\\r\\n    \\\"Name\\\": \\\"派单作业\\\",\\r\\n    \\\"PID\\\": 1029\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1034,\\r\\n    \\\"Name\\\": \\\"派单管理\\\",\\r\\n    \\\"PID\\\": 1029\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1230,\\r\\n    \\\"Name\\\": \\\"派车费用提交审批\\\",\\r\\n    \\\"PID\\\": 1029\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1255,\\r\\n    \\\"Name\\\": \\\"派车成本驳回记录\\\",\\r\\n    \\\"PID\\\": 1029\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1133,\\r\\n    \\\"Name\\\": \\\"电子合同统计表\\\",\\r\\n    \\\"PID\\\": 1029\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1037,\\r\\n    \\\"Name\\\": \\\"到货确认\\\",\\r\\n    \\\"PID\\\": 1036\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1038,\\r\\n    \\\"Name\\\": \\\"装车发运\\\",\\r\\n    \\\"PID\\\": 1036\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1040,\\r\\n    \\\"Name\\\": \\\"车辆监控\\\",\\r\\n    \\\"PID\\\": 1039\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1041,\\r\\n    \\\"Name\\\": \\\"运单追踪\\\",\\r\\n    \\\"PID\\\": 1039\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1045,\\r\\n    \\\"Name\\\": \\\"回单上传\\\",\\r\\n    \\\"PID\\\": 1044\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1206,\\r\\n    \\\"Name\\\": \\\"回单统计\\\",\\r\\n    \\\"PID\\\": 1044\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1049,\\r\\n    \\\"Name\\\": \\\"应收其他费用\\\",\\r\\n    \\\"PID\\\": 1048\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1132,\\r\\n    \\\"Name\\\": \\\"应收其它异动费用\\\",\\r\\n    \\\"PID\\\": 1048\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1096,\\r\\n    \\\"Name\\\": \\\"全部应收费用\\\",\\r\\n    \\\"PID\\\": 1048\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1130,\\r\\n    \\\"Name\\\": \\\"全部异动应收费用\\\",\\r\\n    \\\"PID\\\": 1048\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1092,\\r\\n    \\\"Name\\\": \\\"生成对账单\\\",\\r\\n    \\\"PID\\\": 1048\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1093,\\r\\n    \\\"Name\\\": \\\"对账单管理\\\",\\r\\n    \\\"PID\\\": 1048\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1097,\\r\\n    \\\"Name\\\": \\\"应付其他费用\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1131,\\r\\n    \\\"Name\\\": \\\"应付其它异动\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1112,\\r\\n    \\\"Name\\\": \\\"应付明细表\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1137,\\r\\n    \\\"Name\\\": \\\"代理对账单\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1054,\\r\\n    \\\"Name\\\": \\\"付款单提交\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1250,\\r\\n    \\\"Name\\\": \\\"油卡付款单管理\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1055,\\r\\n    \\\"Name\\\": \\\"付款单管理\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1057,\\r\\n    \\\"Name\\\": \\\"付款单核销\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1188,\\r\\n    \\\"Name\\\": \\\"付款核销(新)\\\",\\r\\n    \\\"PID\\\": 1052\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1113,\\r\\n    \\\"Name\\\": \\\"时效分析表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1127,\\r\\n    \\\"Name\\\": \\\"应收账款明细表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1234,\\r\\n    \\\"Name\\\": \\\"应收账款明细表(V2)\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1217,\\r\\n    \\\"Name\\\": \\\"应收统计表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1129,\\r\\n    \\\"Name\\\": \\\"应付账款明细表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1235,\\r\\n    \\\"Name\\\": \\\"应付账款明细表(V2)\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1201,\\r\\n    \\\"Name\\\": \\\"应付汇总表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1105,\\r\\n    \\\"Name\\\": \\\"毛利分析表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1124,\\r\\n    \\\"Name\\\": \\\"无应收报价统计表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1144,\\r\\n    \\\"Name\\\": \\\"费用未审批明细\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1165,\\r\\n    \\\"Name\\\": \\\"路歌平台订单报表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1157,\\r\\n    \\\"Name\\\": \\\"客户分包汇总表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1158,\\r\\n    \\\"Name\\\": \\\"定位记录表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1187,\\r\\n    \\\"Name\\\": \\\"录单派车及时率\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1228,\\r\\n    \\\"Name\\\": \\\"异常分析表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1229,\\r\\n    \\\"Name\\\": \\\"单量统计表\\\",\\r\\n    \\\"PID\\\": 1058\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1270,\\r\\n    \\\"Name\\\": \\\"新运单指派\\\",\\r\\n    \\\"PID\\\": 1073\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1082,\\r\\n    \\\"Name\\\": \\\"回单统计\\\",\\r\\n    \\\"PID\\\": 1080\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1081,\\r\\n    \\\"Name\\\": \\\"回单上传\\\",\\r\\n    \\\"PID\\\": 1080\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1251,\\r\\n    \\\"Name\\\": \\\"油卡付款审批\\\",\\r\\n    \\\"PID\\\": 1083\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1095,\\r\\n    \\\"Name\\\": \\\"我要审批的\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1108,\\r\\n    \\\"Name\\\": \\\"审批记录\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1210,\\r\\n    \\\"Name\\\": \\\"整车运输成本\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1231,\\r\\n    \\\"Name\\\": \\\"零担运输成本\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1214,\\r\\n    \\\"Name\\\": \\\"我的运输成本\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1233,\\r\\n    \\\"Name\\\": \\\"运输成本记录\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1256,\\r\\n    \\\"Name\\\": \\\"运力其它成本\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1257,\\r\\n    \\\"Name\\\": \\\"客服其它成本\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1267,\\r\\n    \\\"Name\\\": \\\"运力成本记录\\\",\\r\\n    \\\"PID\\\": 1094\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1140,\\r\\n    \\\"Name\\\": \\\"订单管理\\\",\\r\\n    \\\"PID\\\": 1139\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1143,\\r\\n    \\\"Name\\\": \\\"大屏展示\\\",\\r\\n    \\\"PID\\\": 1139\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1142,\\r\\n    \\\"Name\\\": \\\"订单统计\\\",\\r\\n    \\\"PID\\\": 1139\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1184,\\r\\n    \\\"Name\\\": \\\"资金账户管理\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1178,\\r\\n    \\\"Name\\\": \\\"收单\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1189,\\r\\n    \\\"Name\\\": \\\"线下其它费用\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1192,\\r\\n    \\\"Name\\\": \\\"银行收款管理\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1183,\\r\\n    \\\"Name\\\": \\\"费用统计报表\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1193,\\r\\n    \\\"Name\\\": \\\"资金台账报表\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1238,\\r\\n    \\\"Name\\\": \\\"付款明细\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1279,\\r\\n    \\\"Name\\\": \\\"集团付款汇总表\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1280,\\r\\n    \\\"Name\\\": \\\"付款申请报表\\\",\\r\\n    \\\"PID\\\": 1177\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1186,\\r\\n    \\\"Name\\\": \\\"派单管理\\\",\\r\\n    \\\"PID\\\": 1185\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1191,\\r\\n    \\\"Name\\\": \\\"异常复核\\\",\\r\\n    \\\"PID\\\": 1185\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1190,\\r\\n    \\\"Name\\\": \\\"异常列表\\\",\\r\\n    \\\"PID\\\": 1185\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1203,\\r\\n    \\\"Name\\\": \\\"监控看板\\\",\\r\\n    \\\"PID\\\": 1185\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1212,\\r\\n    \\\"Name\\\": \\\"用户管理\\\",\\r\\n    \\\"PID\\\": 1211\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1213,\\r\\n    \\\"Name\\\": \\\"角色管理\\\",\\r\\n    \\\"PID\\\": 1211\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1215,\\r\\n    \\\"Name\\\": \\\"接口管理\\\",\\r\\n    \\\"PID\\\": 1211\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1216,\\r\\n    \\\"Name\\\": \\\"车辆消费记录\\\",\\r\\n    \\\"PID\\\": 1211\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1222,\\r\\n    \\\"Name\\\": \\\"单据推送记录\\\",\\r\\n    \\\"PID\\\": 1221\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1218,\\r\\n    \\\"Name\\\": \\\"外部系统组织\\\",\\r\\n    \\\"PID\\\": 1221\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1237,\\r\\n    \\\"Name\\\": \\\"仓库费用\\\",\\r\\n    \\\"PID\\\": 1236\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1239,\\r\\n    \\\"Name\\\": \\\"生成对账单\\\",\\r\\n    \\\"PID\\\": 1236\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1240,\\r\\n    \\\"Name\\\": \\\"对账单管理\\\",\\r\\n    \\\"PID\\\": 1236\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1242,\\r\\n    \\\"Name\\\": \\\"付款单提交\\\",\\r\\n    \\\"PID\\\": 1236\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1243,\\r\\n    \\\"Name\\\": \\\"付款单管理\\\",\\r\\n    \\\"PID\\\": 1236\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1244,\\r\\n    \\\"Name\\\": \\\"付款单核销\\\",\\r\\n    \\\"PID\\\": 1236\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1241,\\r\\n    \\\"Name\\\": \\\"仓储毛利润报表\\\",\\r\\n    \\\"PID\\\": 1236\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1252,\\r\\n    \\\"Name\\\": \\\"油卡待审批\\\",\\r\\n    \\\"PID\\\": 1251\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1253,\\r\\n    \\\"Name\\\": \\\"油卡已审批\\\",\\r\\n    \\\"PID\\\": 1251\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1254,\\r\\n    \\\"Name\\\": \\\"油卡我发起的\\\",\\r\\n    \\\"PID\\\": 1251\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1284,\\r\\n    \\\"Name\\\": \\\"工单列表\\\",\\r\\n    \\\"PID\\\": 1283\\r\\n  },\\r\\n  {\\r\\n    \\\"ID\\\": 1282,\\r\\n    \\\"Name\\\": \\\"订车管理\\\",\\r\\n    \\\"PID\\\": 1287\\r\\n  }\\r\\n]\"";
        return excelDataString.ToObject<dynamic>();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<dynamic> InserData(long count)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 17:52
        // 修改内容：count 由调用方任意传入，原来可以一次批量插入无限数据把库撑爆，限制在 1-10000 条。
        count = Math.Clamp(count, 1, 10_000);
        for (int i = 0; i < count; i++)
        {
            _ = await dBContext.Set<TestTable>().AddAsync(new TestTable { IntTest = i });
        }
        _ = await dBContext.SaveChangesAsync();
        return "添加成功";
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public dynamic CountTest()
    {
        IEnumerable<TestTable> data = Enumerable.Range(1, (1.5 * 10000).ToInt32()).Select(x => new TestTable { }).ToList();
        Stopwatch w = Stopwatch.StartNew();
        w.Start();
        int c = data.Count();
        w.Stop();
        return new { w.ElapsedMilliseconds, c };
    }

    private static IEnumerable<object>? Objects { get; set; }

    private static readonly int[] sourceArray = [1, 2, 3];

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public dynamic? CacheTest()
    {
        if (Objects is null)
        {
            GetCache();
        }

        return Succee(Objects);
    }
    private void GetCache()
    {
        Objects = [];
        for (int i = 0; i < 1000; i++)
        {
            Objects = Objects.Append(new { name = "我是帅哥" });
        }
        Objects = Objects.ToList();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="testTable"></param>
    /// <returns></returns>
    public async Task<dynamic> PutPrintHeadOrderReceipt(TestTable testTable)
    {

        TestTable? dataBaseTestTable = await dBContext.TestTables
                                                    .AsTracking()
                                                    .FirstOrDefaultAsync(x => x.ID == testTable.ID);//查询并且追踪

        if (dataBaseTestTable is null)
        {
            return Warning(message: "数据不存在，可能已被删除，请刷新");
        }
        if (!sourceArray.Any(x => x == testTable.IntTest))
        {
            return Warning(message: "订单状态异常");
        }

        if (testTable.IntTest == 1)
        {
            dBContext.Entry(dataBaseTestTable).State = EntityState.Detached;
            base.Edit(testTable, dataBaseTestTable);//查询后的按需修改，只改修改的字段
        }

        if (testTable.IntTest == 2)
        {
            dataBaseTestTable.BoolTest = testTable.BoolTest;
            dataBaseTestTable.StringTest = testTable.StringTest;
        }

        if (testTable.IntTest == 3)
        {
            dataBaseTestTable.BoolTest = testTable.BoolTest;
            dataBaseTestTable.EmptyTest = testTable.EmptyTest;
        }

        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "修改成功");

    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<dynamic> QueryTest()
    {
        var dataTable = await dBContext.QueryDataTable(" SELECT d.\"ID\"\r\n  FROM \"DataDictionary\" AS d;");
        _ = await dBContext.QueryAsync<dynamic>(" SELECT d.\"ID\"\r\n  FROM \"DataDictionary\" AS d;");
        return dataTable.DataTableToJSON();
    }

    private unsafe void TestFun()
    {
        Objects?.ForEach((item, index) =>
        {


        });
        Objects?.For(&Fun);

        static void fun(object item, int index)
        {


        };
        Objects?.For(&fun);
    }

    private static void Fun(object item, int index)
    {
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="stringTest"></param>
    /// <param name="dateTimeTest"></param>
    /// <param name="currentPage"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public async Task<IActionResult> GetData(string? stringTest, DateTime? dateTimeTest, int currentPage, int pageSize)
    {

        var data = dBContext.TestTables
            .WhereIf(stringTest is null or "", x => x.StringTest == stringTest)
            .WhereIf(dateTimeTest is null, x => x.DateTimeTest!.Value.Date == dateTimeTest!.Value.Date);
        var count = await data.CountAsync();
        if (count > 0) //如果没有数据你需要错误提示
        {
            return new ObjectResult(new
            {
                //分页
                data = await data.ToPage(currentPage, pageSize).ToListAsync(),
                count
            })
            { StatusCode = 200 };

        }
        else
        {
            return new ObjectResult(new
            {
                mesage = "没有数据"
            })
            { StatusCode = 400 };
        }
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IActionResult PostDataTest(List<TestData> data)
    {
        return Succee(data);
    }

    /// <summary>
    /// 契约锁回调测试
    /// </summary>
    /// <param name="signedData"></param>
    /// <returns></returns>
    public string QYS(SignedData? signedData)
    {
        this.dBContext.TestTables.Add(new TestTable
        {
            StringTest = signedData?.ToJSONASCII()
        });
        this.dBContext.SaveChanges();
        return "success";
    }
}

/// <summary>
/// 
/// </summary>
public class SignedData
{
    /// <summary>
    /// 
    /// </summary>
    public string? Signature { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string? Timestamp { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string? Nonce { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string? Encrypted { get; set; }
}
/// <summary>
/// 
/// </summary>
/// <param name="Name"></param>
public record TestData(string Name);

