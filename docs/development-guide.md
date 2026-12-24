# 业务开发规范（Blog.Fu）

简体中文 | [English](development-guide.en.md)

本文是新增业务模块的参考标准。完整可运行示例：

- 后端：`Blog.Fu.API-main/Blog.Fu.API/Controllers/Demo/DemoItemController.cs`
- 后端：`Blog.Fu.API-main/Blog.Fu.API/Services/Demo/DemoItemService.cs`
- DTO：`Blog.Fu.API-main/Blog.Fu.Entities/DtoModels/Demo/DemoDtos.cs`
- 前端：`blog-fu-angular-main/src/pages/subpage/demo/`
- 前端服务：`blog-fu-angular-main/src/shared/services/demo.service.ts`

## 1. 目录与模块

后端按“业务模块”分文件夹，文件名不再全部堆在根目录：

```text
Blog.Fu.API/
├─ Controllers/
│  ├─ Account/      登录、注册、找回密码
│  ├─ Content/      文章、评论、日记、作者、搜索、站点、仪表盘
│  ├─ Identity/     用户、角色、资源、字典、IP 管理
│  ├─ Chat/         聊天、私信、个人资料、关注关系
│  ├─ Media/        图片、视频、文件工具
│  ├─ Ai/           AI 设置
│  ├─ Tools/        二维码、ffmpeg、模板、考试等工具接口
│  ├─ Demo/         功能演示（新增模块模板）
│  └─ BaseAutoApiController.cs  通用 CRUD 基类
├─ Services/
│  ├─ Account/  Content/  Identity/  Chat/  Media/  Ai/  Tools/  Demo/
│  └─ Infrastructure/  基础设施（BaseAutoService、日志、邮件、刷新令牌）
├─ Utilities/    认证、本地化、过滤器、中间件、种子数据
└─ wwwroot/language/  后端多语言资源
```

规则：

- 新增模块必须建自己的 `Controllers/<Module>`、`Services/<Module>`、`DtoModels/<Module>` 目录。
- 一个业务实体一个 Service；Controller 只做 HTTP 适配，不写 SQL、不写业务分支。
- 跨模块调用通过 Service，不直接访问对方的 Controller。
- 现有代码为兼容保留原命名空间；新模块推荐命名空间与目录一致，例如 `Blog.Fu.API.Controllers.Demo`、`Blog.Fu.API.Services.Demo`。

## 2. 后端分层

### Controller

```csharp
[Controller]
[Route("api/demo/items")]
[Role("主角")]
public sealed class DemoItemController(DemoItemService service) : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> GetList(int page = 1, int size = 10, string? keyword = null)
        => service.GetListAsync(page, size, keyword);

    [HttpPost("upload")]
    [FileSize(5)]
    [FileFormat("png,jpg,jpeg,gif,webp,pdf,txt,md,zip")]
    public Task<IActionResult> Upload(IFormFile file) => service.UploadAsync(file);
}
```

- 显式写 `[HttpGet]`/`[HttpPost]`/`[HttpPut]`/`[HttpDelete]` 与路由模板。
- 权限用 `[Role("主角")]`（Admin 策略）；公开接口用 `[Anonymity]`。
- 文件上传必须加 `[FileSize]` 与 `[FileFormat]`。
- 不在 Controller 里 `new` Service；全部构造函数注入。

### Service

- 构造注入 `BlogDBContext`、`IWebHostEnvironment` 等依赖。
- 所有返回值使用 `Succee` / `Warning` / `Error`，不要抛业务异常给前端。
- 查询使用 `AsNoTracking()`；写操作使用 `AsTracking()`。
- 分页：`page = Math.Max(1, page)`、`size = Math.Clamp(size, 1, 50)`，先 `CountAsync` 再 `Skip/Take`。
- 软删除：只设置 `IsDeleted = true`，查询默认过滤 `!x.IsDeleted`。
- 新增/修改必须设置 `UpdateTime`；新增由 `InitDomainEntity()` / EF 拦截器补齐审计字段。
- 上传：校验空文件、大小、扩展名白名单；文件名使用 GUID；只取 `Path.GetFileName`，禁止客户端路径拼接。

### DTO 与实体

- 入参/出参放 `Blog.Fu.Entities/DtoModels/<Module>`，不要直接把 Entity 暴露给前端。
- 列表 DTO 不返回大字段（正文可截断）；详情 DTO 才返回完整内容。
- 实体继承 `BaseModel`，主键为非空 `Guid`；软删除字段由基类提供。

## 3. 国际化（后端）

- 前端/客户端通过 `language` 请求头传 `zh-CN`、`en`、`de-DE`、`ja-JP`，也兼容 `Accept-Language`。
- 服务端使用 `LanguageResolver` 归一化；缺文件/缺 key 依次回退英文、中文。
- 固定提示优先写入 `wwwroot/language/messages/<lang>.json`，键为中文原文，例如：

```json
{
  "添加成功": "Added successfully",
  "文章不存在或已删除": "Article does not exist or has been deleted"
}
```

- 新增语言时至少补齐：`error/<lang>.json`、`httpCode/<lang>.json`、`utilities/<lang>.json`、`messages/<lang>.json`。
- 新业务文案建议使用统一消息常量/资源 key；若沿用中文文案，请把中文原文加入 `messages` 词典，`MessageLocalizationFilter` 会自动翻译。

## 4. 前端（Angular 后台）

目录模板：

```text
src/pages/subpage/<module>/
├─ <module>.component.ts   # standalone 组件，imports 自己需要的 NgZorro/Cdk 模块
├─ <module>.component.html
└─ <module>.component.scss
src/shared/services/<module>.service.ts
```

- 路由挂到 `/home/<module>`，管理员页面加 `AdminGuard`；菜单由 `ContentMenuSeeder` 幂等补种。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 12:55 --> <!-- 修改内容：Angular 已完成 standalone 迁移，删除 module.ts/routing.ts 模板，改为 loadComponent。 -->
- 路由使用 `loadComponent: () => import(...)` 懒加载，不再创建 feature `NgModule`。
- Service 使用 `@angular/common/http`，返回 `ResponseResult<T>`，统一加 `{ ...isError }`。
- 表格使用 `nz-table` 服务端分页；表单使用 Reactive Forms；上传用 `FormData`。
- 文案统一走 `| t` / `i18n.t()`，不要在模板里硬编码中文。
- 新增语言：在 `shared/i18n/i18n.service.ts` 补 `Lang` 和词典；四语言键集合需保持一致，单测会校验漏 key。德/日语当前为机器翻译初稿，改文案时请同步四份词典。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 13:35 --> <!-- 修改内容：四语言已全量覆盖并有键覆盖测试，补充机翻复核提示。 -->

## 5. 测试

每个新模块至少补：

1. Service 单测：SQLite 内存库 + `ServiceTestDb`，覆盖新增、修改、删除、分页、校验。
2. 集成测试：匿名/普通用户/管理员三种身份的 401/403/200。
3. 路由契约：新接口加入 `Blog.Fu.Test/Contract/swagger-baseline.json`，并更新 operation 数量。
4. 前端：组件/服务单测或 Playwright 冒烟。

```bash
cd Blog.Fu.API-main && dotnet test
cd blog-fu-angular-main && npm run lint && npm run test:unit && npm run build
```

## 6. 提交流程清单

- [ ] Controller 是否只做路由/参数/权限？
- [ ] Service 是否使用 DTO，是否处理分页/软删除/校验？
- [ ] 上传是否限制大小和扩展名，是否使用 GUID 文件名？
- [ ] 是否补了中/英/德/日文案或回退？
- [ ] 是否补了 Service 测试、集成测试、路由契约？
- [ ] 是否更新 README / 架构文档 / 菜单种子？
- [ ] `dotnet test`、Angular/React lint+test+build 是否全绿？
