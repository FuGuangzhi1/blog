# Changelog

简体中文 | [English](CHANGELOG.en.md)

格式参考 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，版本号遵循语义化版本。

## [Unreleased]

### Added

- API 启用 `/api/v1` 版本前缀，旧 `/api` 路径内部重写兼容。
- Angular 后台 13 个页面内联 `HttpClient` 全部抽到 content/identity/workspace/chat/video 服务层。
- 内容生命周期：文章草稿/已发布/定时发布、定时自动发布后台服务、置顶、人工摘要与 SEO 描述。
- 标签系统：标签 CRUD、文章多标签、标签筛选与标签云（`Tag` / `ArticleTag`）。
- 全文搜索增强：文章列表关键字同时匹配标题、正文与标签，并返回命中片段。
- 读者互动：按用户点赞/收藏、我的收藏页、阅读历史与阅读进度、热度按访客按天去重。
- 文章阅读体验：Markdown 目录锚点、顶部阅读进度条、代码块复制、字号调节、Markdown 导出。
- 创作中心：Markdown 导入导出、AI 生成摘要/SEO 描述/标签建议（`/api/v1/aiContent/generate`）。
- 评论审核：敏感词命中进入待审核，后台通过/拒绝，新评论/回复邮件通知。
- 访问统计：前台埋点与后台 PV/UV 趋势、热门页面、来源站点、设备分布。
- 友情链接：后台 CRUD 与前台 `/links` 友链页。
- 邮件订阅：页脚订阅新文章通知，发布新文章时向订阅者发送邮件。
- 前台 PWA（manifest + Service Worker 离线外壳）与 SEO 增强（OG/Twitter 元信息、JSON-LD）。
- 新增 EF Core 迁移 `AddContentFeaturePack` 与接口契约基线更新（321 个 operation）。
- 面试刷题与 AI 模拟面试：题库/题目管理、随机/错题本/到期复习、掌握度曲线与连续打卡统计，
  AI 生成面试题/参考答案/考察要点并评估回答（`/api/study`、`/api/aiInterview`）。
- 生活助手：个人待办（优先级/截止日期/完成/编辑）与习惯每日打卡（连续天数、近 7 天记录），
  前台新增登录可见的 `/life` 页面（`TodoItem`、`Habit`、`HabitCheckin`、`/api/life`）。
- 系统状态监控：运行时长、内存/GC、数据库连接与延迟、内容数据量、AI/邮件配置及定时发布任务状态
  （`/api/systemStatus`，后台「系统状态」页面）。
- 新增 EF Core 迁移 `AddStudyAndLifeFeatures` 与接口契约基线更新（343 个 operation）。
- React 前台聊天页：公共聊天室与好友私聊、联系人搜索、未读数、已读回执、断线重连与自动滚动，
  与 Angular 后台共用 `/api/v1/hub` SignalR Hub，两端可互相实时收发消息。
- Angular 聊天增强：断线/重连后的连接状态提示、房间组重加入、私聊已读/未读状态与已读回执，时间精确到分钟。

### Security

- 删除硬编码钉钉凭据的废弃集成与 `getHandsomeBoy` 彩蛋端点。
- 刷新令牌轮换改为事务 + 条件更新，检测重放并撤销用户全部存活令牌。
- 登录增加连续失败计数与 15 分钟锁定；非开发/测试环境刷新 Cookie 强制 Secure。
- ZIP 密码条件修正、真实 ZIP 解压、解压体积/条目/路径限制；二维码尺寸与内容长度限制。
- 通用 CRUD 控制器要求管理员并保护审计字段；危险运维端点仅管理员/开发测试可用。
- AI Key 加密密钥缺失时 fail closed；AI 请求体流式限制；请求时复核出站地址。

### Changed

- 后端命名空间/目录对齐：`Services.API` → `Services`、`Services/Tool` → `Services/Infrastructure`、`Defaut` → `Default`、`PassWord` → `Password`（表名保持 `PassWord`）。
- 删除未使用的 Redis、RabbitMQ、PDFium、Dapper、DbBulk 等代码与包。
- React 统一 XHR 上传并移除 `@ngify/http`/`rxjs`；i18n 词典拆分为按语言文件。
- Angular 拆分 i18n 词典、重命名 `uilts`/`commpots`、补核心服务与页面测试。
- 构建告警清零，`TreatWarningsAsErrors` 覆盖全部 C# 项目。

### Fixed

- 登录 IP2Region 在 IPv6/IPv4-mapped 地址上抛异常导致 500。
- 登录查询 NoTracking 导致失败计数/密码升级不落库。
- 文件不存在时下载接口抛异常；ZIP 解压失败返回 500。
- Release 工作流 Angular 产物路径、测试环境 React Vite 变量、Docker 网关 `X-Forwarded-Proto` 被覆盖。
- SignalR Hub 路由改为 `/api/v1/hub` 并强制鉴权，修复版本前缀重写导致的聊天连接异常；补消息长度校验与后端多语言文案。

### Tests / CI

- 后端覆盖率门槛提升到 line 60%、branch 40%；Angular/React 覆盖率统计包含全部源码并设置门槛。
- CI 增加 concurrency、最小权限、Docker 运行时冒烟、Lighthouse 分类 error 断言、前端启动失败日志。

## [2026-12-08]

### Added

- 全量国际化：Angular 545 键、React 364 键，zh/en/de/ja 四语言键集合一致，并有单测防漏 key。
- 登录页支持四语言切换；管理页、工具页、彩蛋页接入 i18n。
- 后端评论列表不传 `articleId` 时仅管理员可读。
- 生产环境检测到 Development/Test 固定 JWT 密钥时拒绝启动。
- Tus 上传文件按用户归属鉴权，下载/删除/查询均校验所有者。
- 前端覆盖率门槛：Angular 30%+，React 60%+。
- CI 新增 Docker 镜像构建、CodeQL、Dependency Review、Dependabot、Release 工作流。
- 新增 Issue/PR 模板、SECURITY、CONTRIBUTING、CODEOWNERS。

### Changed

- Angular 后台迁移到 standalone 组件与 `provideRouter` + `loadComponent` 懒加载。
- 领域层解耦：Entities/Common/EFCore 不再引用 ASP.NET Core；`AJAXResult` 与 `IFormFile` 扩展上移到 API。
- Excel 写入由 NPOI 改为 ClosedXML，读取改为 ExcelDataReader；导出统一为 `.xlsx`。
- 验证码/PDF 转图由 ImageSharp 改为 SkiaSharp。
- PDF 转 Word/Excel 使用 PdfPig + OpenXML/ClosedXML。
- Docker 数据库连接串修正为 `ConnectionStrings__SQLite`，SQLite 真正落到 `blog-data` 卷。
- Playwright E2E 在 CI 使用非特权端口 5100，单 worker 串行。
- 许可证统一为 GPL-3.0。

### Fixed

- 容器重建丢数据库、React AI 助手运行时崩溃、首页文章卡跳错路由、登录开放重定向。
- 全局限流恢复；微信登录不再泄露 `session_key`；Dashboard/SQLTemplate/菜单接口补管理员权限。
- Linux 下 Swagger XML 注释大小写导致启动失败。
- `.gitignore` 的 `**/log/` 误伤 Angular log 页面源码。
- 下载大文件时响应流被提前释放、审计拦截器同步保存不写审计字段。

### Security

- 移除 Spire 商业组件及授权绕过代码。
- 移除 NPOI/ImageSharp 及全部已知高危传递依赖，`dotnet list package --vulnerable` 无结果。
- 上传增加文件头校验；转换异常不再回传库异常原文。

## [2026-12-07]

### Added

- 薄控制器架构、Swagger 路由契约测试、后端覆盖率门槛、Playwright E2E、Lighthouse 预算。
- Docker 四容器部署、nginx 网关、安全响应头、演示数据种子。
