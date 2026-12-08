# Changelog

格式参考 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，版本号遵循语义化版本。

## [Unreleased]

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
