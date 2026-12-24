using Blog.Fu.EFCore.Data.DefaultDataConfig;
using Blog.Fu.Entities.DomainModels.Jurisdiction;

namespace Blog.Fu.API.Utilities.Data;

// 新增人：fgz
// 新增时间：2026-12-03 23:45
// 新增内容：内容管理菜单补齐。文章/评论/日记是数据库里已有的设计，但菜单表里缺少对应入口，
//           这里做成幂等的种子方法，新库初始化或已有库升级时都可以重复调用。
internal static class ContentMenuSeeder
{
    // 修改人：fgz
    // 修改时间：2026-12-04 11:32
    // 修改内容：菜单增加所属父级字段，并补充“系统管理 - 回收站”入口。
    private static readonly (string Parent, string Path, string Name, int Sort)[] Menus =
    [
        ("个人管理", "article", "文章管理", 3),
        ("个人管理", "comment", "评论管理", 4),
        ("系统管理", "recycle", "回收站", 5),
        // 新增人：fgz 新增时间：2026-12-05 09:40
        // 新增内容：AI 设置、数据洞察、数据实验室入口。
        ("系统管理", "aiSetting", "AI 设置", 8),
        ("系统管理", "analytics", "数据洞察", 9),
        ("系统管理", "dataLab", "数据实验室", 10),
        ("系统管理", "demo", "功能演示", 11),
        // 新增人：fgz
        // 新增时间：2026-12-21 17:45
        // 新增内容：标签管理、友链管理入口。
        ("个人管理", "tag", "标签管理", 5),
        ("系统管理", "friendLink", "友链管理", 12),
        // 新增人：fgz
        // 新增时间：2026-12-24 11:00
        // 新增内容：系统状态监控入口。
        ("系统管理", "systemStatus", "系统状态", 13)
    ];

    /// <summary>
    /// 确保内容管理菜单存在，并授权给“主角”角色
    /// </summary>
    /// <param name="dbContext"></param>
    /// <returns></returns>
    public static async Task SeedAsync(BlogDBContext dbContext)
    {
        Guid? adminRoleId = await dbContext.Roles
            .Where(x => x.RoleName == "主角")
            .Select(x => (Guid?)x.ID)
            .FirstOrDefaultAsync();

        foreach ((string parentName, string path, string name, int sort) in Menus)
        {
            Guid? parentId = await dbContext.Resources
                .Where(x => x.ParentID == null && x.ResourceName == parentName)
                .Select(x => (Guid?)x.ID)
                .FirstOrDefaultAsync();
            if (parentId is null)
            {
                continue;
            }

            Resource? resource = await dbContext.Resources
                .AsTracking()
                .FirstOrDefaultAsync(x => x.Path == path && !x.IsDeleted);
            if (resource is null)
            {
                resource = new Resource
                {
                    ID = GuidHelper.GetNewSqlGuid(),
                    ParentID = parentId,
                    Level = 1,
                    Path = path,
                    ResourceName = name,
                    Sort = sort,
                    Icon = "bars"
                };
                resource.InitDomainEntity();
                _ = await dbContext.Resources.AddAsync(resource);
                // 修改人：fgz 修改时间：2026-12-04 11:40
                // 修改内容：SaveAddIdentityInterceptor 会在保存时重新生成 BaseModel.ID，
                //           必须先保存拿到最终 ID，再写 RoleResource，否则授权关系会指向旧 ID（菜单不显示）。
                _ = await dbContext.SaveChangesAsync();
            }

            if (adminRoleId is null)
            {
                continue;
            }

            bool granted = await dbContext.RoleResources
                .AnyAsync(x => x.RoleID == adminRoleId && x.ResourceID == resource.ID);
            if (!granted)
            {
                RoleResource roleResource = new()
                {
                    RoleID = adminRoleId,
                    ResourceID = resource.ID
                };
                roleResource.InitDomainEntity();
                _ = await dbContext.RoleResources.AddAsync(roleResource);
            }
        }

        _ = await dbContext.SaveChangesAsync();
    }
}
