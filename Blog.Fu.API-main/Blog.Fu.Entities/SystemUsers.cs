namespace Blog.Fu.Entities;

// 新增人：fgz
// 新增时间：2026-12-04 11:05
// 新增内容：系统内置用户常量。匿名评论需要一个真实存在的用户主键，否则会触发 Comment.UserID 外键约束。
public static class SystemUsers
{
    /// <summary>
    /// 匿名访客用户 ID，与种子数据中的 guest 用户一致
    /// </summary>
    public static readonly Guid GuestId = Guid.Parse("00000000-0000-0000-0000-000000000010");
}
