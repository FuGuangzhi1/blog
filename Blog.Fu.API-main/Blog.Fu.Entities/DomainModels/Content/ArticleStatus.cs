namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章发布状态。Draft 草稿仅作者/管理员可见，Published 公开展示，
//           Scheduled 到达 PublishTime 后由后台服务自动发布。
/// <summary>
/// 文章发布状态
/// </summary>
public enum ArticleStatus
{
    Draft = 0,
    Published = 1,
    Scheduled = 2
}
