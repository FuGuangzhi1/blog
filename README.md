# Blog.Fu 全栈博客

简体中文 | [English](README.en.md)

[![CI](https://github.com/FuGuangzhi1/blog/actions/workflows/ci.yml/badge.svg)](https://github.com/FuGuangzhi1/blog/actions/workflows/ci.yml)
[![CodeQL](https://github.com/FuGuangzhi1/blog/actions/workflows/codeql.yml/badge.svg)](https://github.com/FuGuangzhi1/blog/actions/workflows/codeql.yml)
[![License: GPL-3.0](https://img.shields.io/badge/License-GPL--3.0-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-21-DD0031)](https://angular.dev/)
[![React](https://img.shields.io/badge/React-19-61DAFB)](https://react.dev/)

个人博客全栈项目：**.NET 10 API + Angular 21 后台 + React 19 前台**。

- 架构说明：[docs/architecture.md](docs/architecture.md)
- 业务开发规范：[docs/development-guide.md](docs/development-guide.md)
- 运维/备份/升级：[docs/operations.md](docs/operations.md)
- 接口版本策略：[docs/api-versioning.md](docs/api-versioning.md)
- 贡献流程：[CONTRIBUTING.md](CONTRIBUTING.md) · 安全策略：[SECURITY.md](SECURITY.md) · 变更记录：[CHANGELOG.md](CHANGELOG.md)

## 功能特性

- 内容：文章草稿/发布/定时发布/置顶、多标签、全文搜索（标题/正文/标签）、Markdown 导入导出。
- 阅读：目录锚点、阅读进度条、代码块复制、字号调节、点赞/收藏、阅读历史、相关与上下篇。
- AI：前台 AI 助手与文章导读、后台一键生成摘要/SEO 描述/标签建议。
- 互动与运营：评论审核（敏感词）、邮件通知、新文章邮件订阅、友情链接、RSS/Sitemap。
- 数据：文章/评论趋势、PV/UV 访问趋势、热门页面、来源站点与设备分布。
- 体验：四语言（中/英/德/日）、浅色/深色主题、PWA 离线外壳与 SEO 结构化数据。
- 面试准备：题库/题目管理、随机/错题本/到期复习、掌握度与连续打卡统计、AI 模拟面试。
- 生活助手：个人待办清单与习惯每日打卡（连续天数、近 7 天记录）。
- 系统监控：运行时长、内存/GC、数据库延迟、内容规模、AI/邮件配置与定时发布任务状态。

## 界面预览

<p align="center">
  <img src="docs/images/angular-login.png" alt="Angular 后台登录页" width="49%" />
  <img src="docs/images/angular-dashboard.png" alt="Angular 后台首页" width="49%" />
</p>

<p align="center">
  <img src="docs/images/react-home.png" alt="React 博客首页" width="98%" />
</p>

<p align="center">
  <img src="docs/images/angular-login-mobile.png" alt="Angular 后台移动端登录页" width="260" />
</p>

### AI 与数据能力

<p align="center">
  <img src="docs/images/angular-ai-settings.png" alt="AI 设置" width="49%" />
  <img src="docs/images/angular-analytics.png" alt="数据洞察" width="49%" />
</p>

<p align="center">
  <img src="docs/images/angular-data-lab.png" alt="数据实验室" width="49%" />
  <img src="docs/images/blog-ai-assistant.png" alt="博客 AI 助手" width="49%" />
</p>

<p align="center">
  <img src="docs/images/blog-ai-summary.png" alt="文章 AI 导读" width="72%" />
</p>

### 小工具

<p align="center">
  <img src="docs/images/blog-tools.png" alt="博客小工具" width="82%" />
  <img src="docs/images/blog-whack-a-mole.png" alt="坤坤打地鼠" width="82%" />
</p>

## 目录结构

```text
blog/
├─ Blog.Fu.API-main/        .NET 10 API（Blog.Fu.sln、Blog.Fu.Test 等）
├─ blog-fu-angular-main/    后台管理（Angular 21 + ng-zorro）
├─ blog-fu-react-master/    博客前台（React 19 + Vite 8 + Ant Design 6）
├─ deploy/                  容器环境变量样例与 nginx 反向代理样例
├─ docker-compose.yml       四容器一键启动（API / Angular / React / 网关）
├─ scripts/                 安装 / 启动 / 测试 / 迁移 / 备份 / 打包脚本
├─ docs/                    架构、开发规范、运维与界面预览
├─ .github/workflows/       CI、CodeQL、Dependency Review、Release
├─ README.md / README.en.md
└─ CHANGELOG.md
```

## 技术栈

| 层 | 技术 |
|---|---|
| API | .NET 10、ASP.NET Core、EF Core 10、SQLite（默认）/ SQL Server、SignalR、Scalar |
| 测试 | MSTest + WebApplicationFactory、Coverlet、Playwright、Vitest |
| 后台 | Angular 21 standalone、ng-zorro-antd、ECharts、SignalR |
| 前台 | React 19、Vite 8、Ant Design 6、react-router-dom 6 |
| 工程化 | GitHub Actions、CodeQL、Dependabot、Docker Compose、nginx |

## 环境要求

| 依赖 | 版本 | 说明 |
|---|---|---|
| .NET SDK | 10.0+ | 项目目标 `net10.0`，已开启 `RollForward` |
| Node.js | 24.14+ | Angular 21 要求 Node ≥ 24 |
| npm | 9+ | 随 Node 安装 |
| 数据库 | SQLite（默认） | 开发/测试无需额外安装；SQL Server 需为该 Provider 单独生成迁移 |

## 快速开始（Windows）

```bat
scripts\install.bat
scripts\start-dev.bat
```

| 脚本 | 作用 |
|---|---|
| `scripts\install.bat` | 检查 .NET/Node，还原 NuGet，安装两个前端依赖 |
| `scripts\start-dev.bat` | API `1000` + Angular `4200` + React `3000` |
| `scripts\start-test.bat` | API `5100` + Angular `4201` + React `3001`，独立 `blog-test.db` |
| `scripts\start-prod.bat` | Release 发布 API、构建前端生产包并启动 API |
| `scripts\test.bat` | `dotnet test` + Angular/React lint、单测、构建 |
| `scripts\init-db.bat` | 初始化开发库；`init-db.bat test` 初始化测试库 |
| `scripts\seed-data.bat` | 写入演示文章/评论/日记；`seed-data.bat test` 写测试库 |
| `scripts\db-migrate.bat` | 执行 EF Core 迁移（首次安装 dotnet-ef 到 `.tools`） |
| `scripts\backup.bat` / `restore.bat` | SQLite 备份与恢复 |
| `scripts\pack.bat` | 打包 API / Angular / React 产物 |
| `scripts\stop.bat` / `clean.bat` | 按端口停止服务 / 清理构建产物 |

## 端口与账号

| 环境 | API | Angular | React | 数据库 |
|---|---|---|---|---|
| 开发 | http://localhost:1000 | http://localhost:4200 | http://localhost:3000 | `Blog.Fu.API\blog.db` |
| 测试 | http://localhost:5100 | http://localhost:4201 | http://localhost:3001 | `Blog.Fu.API\blog-test.db` |
| 正式 | 由 Nginx/IIS 反向代理 | 由 Nginx/IIS 托管 | 由 Nginx/IIS 托管 | 环境变量指定 |

默认管理员账号：`1314520`。开发/测试种子密码只用于本地调试，请勿在生产沿用。

**生产环境必须在首次启动前设置 `Security__InitialAdminPassword`（至少 8 位）**：数据库仍是种子密码时 API 会用新密码替换；未设置且仍使用种子密码时 API 拒绝启动。

- 开发接口文档（Scalar）：<http://localhost:1000/scalar/v1>
- 测试接口文档（Scalar）：<http://localhost:5100/scalar/v1>
- 健康检查：`/health`

## 配置

- 业务接口统一为 `/api/v1/...`；旧 `/api/...` 由服务端内部重写兼容，详见 [docs/api-versioning.md](docs/api-versioning.md)。

API 配置位于 `Blog.Fu.API-main/Blog.Fu.API/appsettings.json`，生产环境通过环境变量覆盖。

```bat
set JWTToken__Secret=至少32位随机密钥
set ConnectionStrings__SQLite=Data Source=blog.db;
:: 或 SQL Server（历史拼写 SQLSever 仍兼容）
set UseSQL=SQLServer
set ConnectionStrings__SQLServer=Data Source=...;Initial Catalog=blog;User ID=...;Password=...
set Cors__AllowedOrigins__0=https://your-frontend.example.com
set Security__InitialAdminPassword=至少8位初始密码
set Swagger__Enabled=false
```

说明：

- 运行时读取 `ConnectionStrings:{UseSQL}`，不是 `ConnectionStrings__Default`；`Default` 仅用于设计时 SQLite 工厂。
- 仓库只内置 SQLite EF 迁移；切到 SQL Server 等其他 Provider 需要独立迁移程序集，或关闭 `Database__AutoCreate` 并预先建表。
- 邮件、微信小程序等可选配置见 `appsettings.json` 与 [SECURITY.md](Blog.Fu.API-main/SECURITY.md)。

## 认证与会话

- 访问令牌（JWT）只保存在前端内存，不写 localStorage。
- 刷新令牌落库，只存 SHA256 哈希，通过 HttpOnly + SameSite=Lax Cookie 传输；支持过期、撤销、轮换与重放检测。
- 访问令牌过期后前端自动调用 `account/refreshToken` 续期并重试一次。
- 登录连续失败会累计并在 5 次后锁定 15 分钟；账号找回与注册验证码均有独立限流。
- 退出登录调用 `account/logout`，服务端撤销刷新令牌。

## AI 助手

后台「系统管理 → AI 设置」可配置任意兼容 OpenAI `/chat/completions` 的模型：

- 自定义接口地址、模型、API Key、温度、最大输出 Token、系统提示词。
- API Key 使用 AES-GCM 加密入库，接口只返回掩码；加密密钥来自 `JWTToken__Secret`。
- 前台匿名接口按 IP 限流；后台接口需要「主角」角色。
- 生产环境只允许公网 HTTP(S)；开发/测试可使用本地 Ollama。
- 更换 JWT 密钥后需要重新填写 Key。

## 生产部署

### Docker Compose（推荐）

```bash
copy deploy\.env.example .env
# 填写 JWT_TOKEN_SECRET 与 INITIAL_ADMIN_PASSWORD
docker compose up -d --build
```

| 服务 | 作用 | 入口 |
|---|---|---|
| `react` | React 博客前台（非 root nginx） | `/` |
| `angular` | Angular 后台（非 root nginx） | `/admin/` |
| `api` | .NET API（SignalR / SSE / 文件） | `/api/`、`/health` |
| `gateway` | nginx 反向代理 | `8088`（默认） |

- 数据库、头像、图库、视频、临时文件、日志分别使用命名卷，容器重建不丢数据。
- 首次启动 `Database__AutoCreate=true` 自动迁移；已有库重复执行幂等。
- API 容器以非 root 用户运行，带 `/health` 健康检查；前端容器也以非 root 运行并带健康检查。
- 生产请在网关外层终止 HTTPS，并确保传入 `X-Forwarded-Proto: https`；网关会保留外部传入的协议头。
- 备份/恢复、升级与回滚见 [docs/operations.md](docs/operations.md)。

### 非容器部署

- API：`Blog.Fu.API-main\publish`
- Angular：`blog-fu-angular-main\dist\blog-fu-angular\browser`
- React：`blog-fu-react-master\build`

前端静态文件交给 Nginx / IIS；React 使用 BrowserRouter，静态服务器必须把未知路径回退到 `index.html`。示例见 [deploy/nginx/blog.conf](deploy/nginx/blog.conf)。

> 生产环境必须使用 HTTPS。仓库不含真实密钥；JWT 密钥为空或不足 32 字节时 API 启动失败。

## 测试与质量

```bash
# 后端
cd Blog.Fu.API-main
dotnet test Blog.Fu.Test/Blog.Fu.Test.csproj -c Release

# Angular
cd blog-fu-angular-main
npm run lint
npm run test:coverage
npm run build

# React
cd blog-fu-react-master
npm run typecheck
npm run lint
npm run test:coverage
npm run build
```

当前门槛：

| 端 | 门槛 |
|---|---|
| API | line ≥ 60%、branch ≥ 40% |
| Angular | statements/lines ≥ 45%、branches ≥ 34%、functions ≥ 38% |
| React | statements/lines ≥ 60%、branches ≥ 46%、functions ≥ 50% |
| E2E | Playwright 登录 / 文章 / 国际化 / 视觉冒烟 |
| 性能 | Lighthouse 资源预算 + 性能/无障碍/SEO 断言 |

CI 包含 API、Angular、React、Playwright E2E、Docker 镜像与运行时冒烟五个 job；CodeQL、Dependency Review、Dependabot 独立运行。

## 已知限制

- 仓库只内置 SQLite 迁移；SQL Server/MySQL/PostgreSQL/Oracle 需要各自维护迁移程序集。
- SQLite 适合单实例个人博客，不支持多副本并发写。
- 生产 HTTPS、DNS、证书与外部监控平台不在仓库范围内。
- 德/日语为机器翻译初稿，建议母语者复核。

## 许可证

本项目统一使用 **GNU General Public License v3.0（GPL-3.0）**。根目录与三个子项目的 `LICENSE` 均为同一份 GPL-3.0 文本。

完整历史变更见 [CHANGELOG.md](CHANGELOG.md)。
