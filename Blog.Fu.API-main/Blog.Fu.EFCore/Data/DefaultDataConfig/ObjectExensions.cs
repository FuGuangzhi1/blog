using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.EFCore.Data.DefaultDataConfig;

public static partial class Extensions
{
    /// <summary>
    /// Initialization of database entity base data
    /// </summary>
    /// <param name="object"></param>
    // 修改人：fgz
    // 修改时间：2026-12-07 13:35
    // 修改内容：删除从未被调用过的 isAddIdValue 分支；主键改为非空 Guid 后由 EF/拦截器统一生成。
    public static void InitDomainEntity<T>(this T @object) where T : IEntityCommon, ISoftDelete
    {
        @object.CreateTime = DateTime.Now;
        @object.UpdateTime = null;
        @object.IsDeleted = false;
        @object.Creator = "System";
    }
}
