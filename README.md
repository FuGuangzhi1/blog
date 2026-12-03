# Blog.Fu 全栈博客

| 目录 | 说明 | 技术栈 |
|---|---|---|
| `Blog.Fu.API-main/` | 博客 API | .NET 9、EF Core、SQLite / SQL Server、Swagger |
| `blog-fu-angular-main/` | 后台管理 | Angular 17、ng-zorro-antd |
| `blog-fu-react-master/` | 博客前台 | React 18、Ant Design 5 |

## 快速开始

### 1. 启动 API

```bash
cd Blog.Fu.API-main/Blog.Fu.API-main
dotnet build Blog.Fu.sln
dotnet run --project Blog.Fu.API
```

首次启动后初始化数据库（开发环境专用端点）：

```bash
curl -X POST http://localhost:1000/dev/database/init
```

默认管理员：`1314520` / `Fgz123456`（登录后请立即修改）。
Swagger（仅开发环境）：<http://localhost:1000/swagger>

### 2. 启动后台管理

```bash
cd blog-fu-angular-main/blog-fu-angular-main
npm install
npm start          # http://localhost:4200
```

### 3. 启动博客前台

```bash
cd blog-fu-react-master/blog-fu-react-master
npm install
cp .env.example .env.local   # 按需修改 REACT_APP_API_BASE_URL
npm start                    # http://localhost:3000
```

## 本次整改（2026-12-03）

### 安全

- 移除 `AccessToken: fgz` 万能后门；应急密钥改为环境变量 `Security__BossKey`（≥32 位）。
- 仓库内所有真实凭据（JWT Secret、数据库密码、SMTP 授权码、微信 AppSecret、企微机器人 key）已移除。
- 修复匿名 SSRF、任意文件覆盖、命令注入、代码生成器路径穿越。
- 密码由无盐 MD5 改为 PBKDF2-SHA256；历史 MD5 登录后自动升级。
- 验证码答案不再通过响应头/日志下发。
- 用户、角色、字典、IP、考试、日记、ffmpeg 等管理接口补充「主角」角色校验。
- Swagger 默认仅开发环境；CORS 改为白名单；限流按 IP 维度。

> **部署前必须轮换密钥**，详见 [`Blog.Fu.API-main/Blog.Fu.API-main/SECURITY.md`](Blog.Fu.API-main/Blog.Fu.API-main/SECURITY.md)。

### 正确性

- 修复批量编辑不落库、字典/菜单递归条件写反、`hostingEnvironment + path` 路径拼接、
  Tus 元数据空引用、语言包缺 key 导致 500、SMTP 端口/用户名未生效等问题。
- 修复 Angular 把 refreshToken 当 accessToken、401 不清理会话、密码明文存 localStorage、
  HTTP Context 配置失效、`Global.service` 大小写导致 Linux 构建失败。
- 修复 React `iKUN` 大小写导入、删除空组件、移除假的登录逻辑。

### 功能

- 后台「用户管理」：列表、搜索、删除。
- 后台「角色管理」：列表、新增、编辑、删除。
- 后台顶栏新增退出登录。
- React 前台接口地址改为环境变量配置。

### 工程

- 测试项目补上项目引用，新增 30 个单元测试（密码哈希、SSRF 校验、JWT 签发/验签）。
- CI 从 .NET 6 改为 .NET 9，并在 CI 中执行测试。
- 清理 300MB+ `bin/obj`、`nagios/win-ffmpeg.rar`、`夜生活.dio`、`Template.exe`、
  67 张未使用的状态码图片等；垃圾文件已移到 `_archive_repo_junk/`（可恢复）。
- 修改前的源码备份在 `_backup_src_*/`。

## 已知限制

- 后台的日记、权限、收藏、学习、聊天、个人信息等页面仍是占位页。
- 数据库没有 EF 迁移文件，生产环境应补充迁移而不是 `EnsureCreated`。
- Angular 生产环境仍使用 HTTP + 固定 IP，正式部署请改为 HTTPS 域名。
