namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：评论审核状态。命中敏感词的新评论进入 Pending，管理员审核后变为 Approved/Rejected。
/// <summary>
/// 评论审核状态
/// </summary>
public enum CommentStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}
