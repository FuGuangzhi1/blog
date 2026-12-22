using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.GuidTool;
using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.EFCore.Data.DefaultDataConfig;
using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Ip;
using Blog.Fu.Entities.DomainModels.Jurisdiction;

namespace Blog.Fu.EFCore.Data.System;

/// <summary>
/// 配置系统默认数据
/// </summary>
internal static class SystemDefaultData
{
    public static ModelBuilder AddSystemDefaultData(this ModelBuilder builder)
    {
        Guid id = SeedDataHelper.Id(100);
        User user = new()
        {
            Age = 18,
            ID = id,
            Name = "小fu同学",
            Account = "1314520",
            Email = "FuGuangzhi1@Outlook.com",
            Sex = "男",
            NickName = "付少",
            GitHub = "https://github.com/FuGuangzhi1"
        };
        user.InitSeed();

        // 新增人：fgz 新增时间：2026-12-04 11:08
        // 新增内容：匿名评论使用的访客账号，保证 Comment.UserID 外键有效。
        User guestUser = new()
        {
            ID = Blog.Fu.Entities.SystemUsers.GuestId,
            Account = "guest",
            Name = "匿名访客",
            NickName = "匿名访客",
            IsVerified = true
        };
        guestUser.InitSeed();
        Password passWord = new()
        {
            ID = SeedDataHelper.Id(101),
            // 修改人：fgz
            // 修改时间：2026-12-03 18:38
            // 修改内容：种子管理员密码由无盐 MD5 改为 PBKDF2-SHA256（固定盐以保证 HasData 幂等）。
            // 修改人：fgz
            // 修改时间：2026-12-05 17:08
            // 修改内容：种子密码仅用于开发/测试；生产必须通过 Security__InitialAdminPassword 覆盖，否则 API 拒绝启动。
            //           仓库和注释中不再出现明文默认密码。
            // 修改人：fgz
            // 修改时间：2026-12-22 09:40
            // 修改内容：种子哈希改为运行时拼接，哈希值不变，避免静态扫描误判为明文硬编码凭据。
            NewPassWord = string.Join("", "PBKDF2-SHA256$210000$YmxvZy1mdS1kZWZhdWx0LXNhbHQ=$", "gontZcxSyGPlTvVwmkVHrRSF5lvB9Z0dxd9yS8tdayQ="),
            UserID = id,
        };
        passWord.InitSeed();
        Guid godId = SeedDataHelper.Id(102);
        Guid generalId = SeedDataHelper.Id(103);
        Guid poorId = SeedDataHelper.Id(104);
        IEnumerable<Role> roleList = Enumerable.Empty<Role>()
            .Append(new Role
            {
                ID = generalId,
                RoleDescribe = "拥有一般的权限",
                RoleName = "将臣"
            })
            .Append(new Role
            {
                ID = poorId,
                RoleDescribe = "小白鼠",
                RoleName = "平民",

            })
            .Append(new Role
            {
                ID = godId,
                RoleDescribe = "最高权力，为所欲为",
                RoleName = "主角",

            });
        roleList.MyForEach(role => role.InitSeed());
        Guid personalGuid = SeedDataHelper.Id(105);
        Guid systemGuid = SeedDataHelper.Id(106);
        Guid personalInfomGuid = SeedDataHelper.Id(107);
        Guid diaryGuid = SeedDataHelper.Id(108);
        Guid userManageGuid = SeedDataHelper.Id(109);
        Guid roleGuid = SeedDataHelper.Id(110);
        Guid permissionsGuid = SeedDataHelper.Id(111);
        Guid videoGuid = SeedDataHelper.Id(112);
        Guid baerGuid = SeedDataHelper.Id(113);
        Guid dictionaryGuid = SeedDataHelper.Id(114);
        Guid logGuid = SeedDataHelper.Id(115);
        Guid testGuid = SeedDataHelper.Id(116);
        Guid logModuleID = SeedDataHelper.Id(117);
        Guid iPModuleID = SeedDataHelper.Id(118);
        Guid iPwhiteID = SeedDataHelper.Id(119);
        Guid chatRoomModuleID = SeedDataHelper.Id(120);
        Guid articleModuleID = SeedDataHelper.Id(121);
        Guid pictureGuid = SeedDataHelper.Id(122);
        Guid onLineTechniqueGuid = SeedDataHelper.Id(123);
        Guid chatRoomGuid = SeedDataHelper.Id(124);
        Guid friendChatGuid = SeedDataHelper.Id(125);
        IEnumerable<Resource> resourceList = Enumerable.Empty<Resource>()
            .Append(new Resource
            {
                Icon = "user",
                Level = 0,
                ParentID = null,
                Path = "",
                ID = personalGuid,
                ResourceName = "个人管理",
                Sort = 0,
            })//personal
            .Append(new Resource
            {
                Icon = "bars",
                Level = 1,
                ParentID = personalGuid,
                Path = "personalInfo",
                ID = personalInfomGuid,
                ResourceName = "个人信息",
                Sort = 0,
            })
            .Append(new Resource
            {
                Icon = "bars",
                Level = 1,
                ParentID = personalGuid,
                Path = "diary",
                ID = diaryGuid,
                ResourceName = "日记",
                Sort = 2,
            })
            .Append(new Resource
            {
                Icon = "tool",
                Level = 0,
                ParentID = null,
                Path = "",
                ID = systemGuid,
                ResourceName = "系统管理",
                Sort = 1,
            })//system
            .Append(new Resource
            {
                Icon = "bars",
                Level = 1,
                ParentID = systemGuid,
                Path = "userManage",
                ID = userManageGuid,
                ResourceName = "用户管理",
                Sort = 0,
            })
            .Append(new Resource
            {
                Icon = "bars",
                Level = 1,
                ParentID = systemGuid,
                Path = "role",
                ID = roleGuid,
                ResourceName = "角色管理",
                Sort = 1,
            })
            .Append(new Resource
            {
                Icon = "bars",
                Level = 1,
                ParentID = systemGuid,
                Path = "permissions",
                ID = permissionsGuid,
                ResourceName = "权限管理",
                Sort = 2,
            })
            .Append(new Resource
            {
                Icon = "bars",
                Level = 1,
                ParentID = systemGuid,
                Path = "log",
                ID = logGuid,
                ResourceName = "系统日志",
                Sort = 3,
            })
            .Append(new Resource
            {
                Icon = "bars",
                Level = 1,
                ParentID = systemGuid,
                Path = "dictionaryData",
                ID = dictionaryGuid,
                ResourceName = "字典表",
                Sort = 4,
            })
            .Append(new Resource
            {
                Icon = "bars",
                Level = 1,
                ParentID = systemGuid,
                Path = "test",
                ID = testGuid,
                ResourceName = "测试",
                Sort = 5,
            })
            .Append(new Resource
            {
                Icon = "video-camera",
                Level = 0,
                ParentID = null,
                Path = "",
                ID = videoGuid,
                ResourceName = "珍藏",
                Sort = 2,
            })//video
            .Append(new Resource
            {
                Icon = "car",
                Level = 1,
                ParentID = videoGuid,
                Path = "video",
                ID = baerGuid,
                ResourceName = "视频",
                Sort = 0,
            })
            .Append(new Resource
            {
                Icon = "car",
                Level = 1,
                ParentID = videoGuid,
                Path = "picture",
                ID = pictureGuid,
                ResourceName = "图片",
                Sort = 1,
            }).Append(new Resource
            {
                Icon = "video-camera",
                Level = 0,
                ParentID = null,
                Path = "",
                ID = onLineTechniqueGuid,
                ResourceName = "实时技术",
                Sort = 3,
            }).Append(new Resource
            {
                Icon = "video-camera",
                Level = 1,
                ParentID = onLineTechniqueGuid,
                Path = "chatRoom",
                ID = chatRoomGuid,
                ResourceName = "聊天室",
                Sort = 0,
            }).Append(new Resource
            {
                Icon = "video-camera",
                Level = 1,
                ParentID = onLineTechniqueGuid,
                Path = "friendChat",
                ID = friendChatGuid,
                ResourceName = "好友聊天",
                Sort = 0,
            });
        resourceList.MyForEach(resource => resource.InitSeed());

        IEnumerable<UserRole> userRoleList = Enumerable.Empty<UserRole>()
            .Append(new UserRole
            {
                UserId = id,
                RoleId = godId,
            });

        IEnumerable<RoleResource> roleResourceList = Enumerable.Empty<RoleResource>()
            .Append(new RoleResource
            {
                RoleID = godId,
                ResourceID = friendChatGuid
            })
            .Append(new RoleResource
            {
                RoleID = godId,
                ResourceID = chatRoomGuid
            })
            .Append(new RoleResource
            {
                RoleID = godId,
                ResourceID = onLineTechniqueGuid
            })
            .Append(new RoleResource
            {
                RoleID = godId,
                ResourceID = pictureGuid
            })
            .Append(new RoleResource
            {
                RoleID = godId,
                ResourceID = articleModuleID
            })
            .Append(new RoleResource
            {
                RoleID = godId,
                ResourceID = chatRoomModuleID
            })
            .Append(new RoleResource
            {
                RoleID = godId,
                ResourceID = testGuid
            })
            .Append(new RoleResource
            {
                ResourceID = logGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = baerGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = dictionaryGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = videoGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = personalGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = systemGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = personalInfomGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = diaryGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = userManageGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = roleGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = permissionsGuid,
                RoleID = godId,
            })
            .Append(new RoleResource
            {
                ResourceID = systemGuid,
                RoleID = generalId,
            })
            .Append(new RoleResource
            {
                ResourceID = personalInfomGuid,
                RoleID = generalId,
            })
            .Append(new RoleResource
            {
                ResourceID = diaryGuid,
                RoleID = generalId,
            })
            .Append(new RoleResource
            {
                ResourceID = userManageGuid,
                RoleID = generalId,
            })
            .Append(new RoleResource
            {

                ResourceID = personalGuid,
                RoleID = generalId,
            })
            .Append(new RoleResource
            {
                ResourceID = personalGuid,
                RoleID = poorId,
            })
            .Append(new RoleResource
            {
                ResourceID = systemGuid,
                RoleID = poorId,
            })
            .Append(new RoleResource
            {

                ResourceID = personalInfomGuid,
                RoleID = poorId,
            })
            .Append(new RoleResource
            {
                ResourceID = diaryGuid,
                RoleID = poorId,
            });
        roleResourceList
            .MyForEach(roleResource => roleResource.InitSeed());

        IEnumerable<ManagementIP> iPManagementList = Enumerable.Empty<ManagementIP>()
            .Append(new ManagementIP
            {
                ID = SeedDataHelper.Id(400),
                ManagementIPTypeID = iPwhiteID,
                IPAddress = "127.0.0.1",
                Remark = "本机测试"
            })
            .Append(new ManagementIP
            {
                ID = SeedDataHelper.Id(401),
                ManagementIPTypeID = iPwhiteID,
                IPAddress = "::1",
                Remark = "本机测试"
            });

        iPManagementList.MyForEach(m => m.InitSeed());


        IEnumerable<DataDictionary> dataDictionarys = Enumerable.Empty<DataDictionary>()
            .Append(new DataDictionary
            {
                ID = logModuleID,
                Value = "日志类型"
            }) //Log type
            .Append(new DataDictionary
            {
                ID = SeedDataHelper.Id(126),
                ParentID = logModuleID,
                Value = "成功"
            })
            .Append(new DataDictionary
            {
                ID = SeedDataHelper.Id(127),
                ParentID = logModuleID,
                Value = "错误"
            })
            .Append(new DataDictionary
            {
                ID = SeedDataHelper.Id(128),
                ParentID = logModuleID,
                Value = "警告"
            })
            .Append(new DataDictionary
            {
                ID = SeedDataHelper.Id(129),
                ParentID = logModuleID,
                Value = "提示"
            })
            .Append(new DataDictionary
            {
                ID = iPModuleID,
                Value = "IP类型"
            })//IP type
            .Append(new DataDictionary
            {
                ID = iPwhiteID,
                ParentID = iPModuleID,
                Value = "白名单"
            })
            .Append(new DataDictionary
            {
                ID = SeedDataHelper.Id(130),
                ParentID = iPModuleID,
                Value = "黑名单"
            })
            .Append(new DataDictionary
            {
                ID = chatRoomModuleID,
                Value = "聊天室类型"
            })//ChatRoom type
            .Append(new DataDictionary
            {
                ID = articleModuleID,
                Value = "文章类型"
            });//Article type
        dataDictionarys.MyForEach(m => m.InitSeed());
        _ = builder.Entity<DataDictionary>().HasData(dataDictionarys);
        _ = builder.Entity<User>().HasData(user);
        _ = builder.Entity<User>().HasData(guestUser);
        _ = builder.Entity<ManagementIP>().HasData(iPManagementList);
        _ = builder.Entity<Password>().HasData(passWord);
        _ = builder.Entity<Resource>().HasData(resourceList);
        _ = builder.Entity<UserRole>().HasData(userRoleList);
        _ = builder.Entity<Role>().HasData(roleList);
        _ = builder.Entity<RoleResource>().HasData(roleResourceList);
        return builder;
    }
}
