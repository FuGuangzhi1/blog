using Blog.Fu.EFCore.Extension;
using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Test.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Common;

// 新增人：fgz
// 新增时间：2026-12-07 19:05
// 新增内容：EF Core 查询扩展、软删除等基础设施测试。
[TestClass]
public sealed class InfrastructureHelpersTests
{
    [TestMethod]
    public void LinqExtensions_FilterPageAndExpressions()
    {
        List<Article> articles =
        [
            new Article { ID = Guid.NewGuid(), Title = "A", CreateTime = DateTime.Now.AddDays(-2) },
            new Article { ID = Guid.NewGuid(), Title = "B", CreateTime = DateTime.Now.AddDays(-1) },
            new Article { ID = Guid.NewGuid(), Title = "C", CreateTime = DateTime.Now }
        ];
        IQueryable<Article> query = articles.AsQueryable();

        Assert.AreEqual(3, query.WhereIf(true, x => true).Count());
        Assert.AreEqual(3, query.WhereIf(true, x => false).Count());
        Assert.AreEqual(1, query.WhereAll(x => x.Title != "A", x => x.Title != "B").Count());
        Assert.AreEqual(2, query.ToPage(x => x.CreateTime, isDesc: true, currentPage: 1, pageSize: 2).Count());
        Assert.AreEqual(2, query.ToPage(currentPage: 1, pageSize: 2).Count());
        Assert.AreEqual(3, query.OrderByIf(true, "CreateTime").Count());
        Assert.AreEqual(3, query.OrderByIf(false, "").Count());
        Assert.IsNotNull(query.SelectIf(true, "Title"));

        Assert.IsTrue(LinqExensions.True<Article>().Compile()(articles[0]));
        Assert.IsFalse(LinqExensions.False<Article>().Compile()(articles[0]));
        var or = LinqExensions.True<Article>().Or(x => x.Title == "A");
        Assert.IsTrue(or.Compile()(articles[0]));
        var and = LinqExensions.True<Article>().And(x => x.Title == "A");
        Assert.IsTrue(and.Compile()(articles[0]));
    }

    [TestMethod]
    public void DbSetSoftDelete_OnlyChangesDeletedFlag()
    {
        using ServiceTestDb db = new();
        Article article = db.AddArticle(title: "软删除");
        db.Context.Articles.SoftDelete(article);
        _ = db.Context.SaveChanges();
        Article saved = db.Context.Articles.IgnoreQueryFilters().Single(x => x.ID == article.ID);
        Assert.IsTrue(saved.IsDeleted);
    }

}
