using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.EFCore.Data.DefaultDataConfig;

// 新增人：fgz
// 新增时间：2026-12-04 10:55
// 新增内容：种子数据固定 ID 与固定时间，避免 HasData 使用动态值导致 EF 模型每次构建都变化
//           （EF 10 会因此抛出 PendingModelChangesWarning，迁移无法执行）。
internal static class SeedDataHelper
{
    /// <summary>
    /// 种子数据的固定创建时间
    /// </summary>
    public static readonly DateTime SeedTime = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>
    /// 生成稳定的种子 GUID，例如 Id(1) -> 00000000-0000-0000-0000-000000000001
    /// </summary>
    /// <param name="number"></param>
    /// <returns></returns>
    public static Guid Id(int number) => Guid.Parse($"00000000-0000-0000-0000-{number:D12}");

    /// <summary>
    /// 初始化种子实体（固定时间）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="entity"></param>
    public static void InitSeed<T>(this T entity) where T : IEntityCommon, ISoftDelete
    {
        entity.CreateTime = SeedTime;
        entity.UpdateTime = null;
        entity.IsDeleted = false;
        entity.Creator = "System";
    }

    /// <summary>
    /// 初始化种子实体并指定固定主键
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="entity"></param>
    /// <param name="id"></param>
    public static void InitSeed<T>(this T entity, Guid id) where T : BaseModel
    {
        entity.ID = id;
        entity.CreateTime = SeedTime;
        entity.UpdateTime = null;
        entity.IsDeleted = false;
        entity.Creator = "System";
    }
}
