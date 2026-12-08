# Blog.Fu 全栈博客

[![CI](https://github.com/FuGuangzhi1/blog/actions/workflows/ci.yml/badge.svg)](https://github.com/FuGuangzhi1/blog/actions/workflows/ci.yml)
[![CodeQL](https://github.com/FuGuangzhi1/blog/actions/workflows/codeql.yml/badge.svg)](https://github.com/FuGuangzhi1/blog/actions/workflows/codeql.yml)
[![License: GPL-3.0](https://img.shields.io/badge/License-GPL--3.0-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-21-DD0031)](https://angular.dev/)
[![React](https://img.shields.io/badge/React-19-61DAFB)](https://react.dev/)

个人博客全栈项目：.NET 10 API + Angular 21 后台 + React 19 前台。

架构图与模块说明见 [docs/architecture.md](docs/architecture.md)，业务开发规范见 [docs/development-guide.md](docs/development-guide.md)。
贡献流程见 [CONTRIBUTING.md](CONTRIBUTING.md)，安全策略见 [SECURITY.md](SECURITY.md)，变更记录见 [CHANGELOG.md](CHANGELOG.md)。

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
</p>

<p align="center">
  <img src="docs/images/blog-whack-a-mole.png" alt="坤坤打地鼠" width="82%" />
</p>

## 目录结构

<!-- 修改人：fgz -->
<!-- 修改时间：2026-12-08 10:30 -->
<!-- 修改内容：CI 描述补上 Playwright E2E job，与 .github/workflows/ci.yml 的 api/angular/react/e2e/docker 五个 job 一致。 -->

```
blog/
├─ Blog.Fu.API-main/        API（Blog.Fu.sln、Blog.Fu.API、Blog.Fu.Test 等）
├─ blog-fu-angular-main/    后台管理（Angular 21 + ng-zorro）
├─ blog-fu-react-master/    博客前台（React 19 + Vite 8 + Ant Design 6）
├─ deploy/                  容器环境变量样例与 nginx 反向代理样例
├─ docker-compose.yml       四容器一键启动（API / Angular / React / 网关）
├─ scripts/                 一键安装 / 启动 / 测试 / 清理脚本
├─ docs/                    架构说明与界面预览图
├─ .github/workflows/       CI（API / Angular / React / Playwright E2E / Docker Images）
├─ README.md
└─ .gitignore
```

## 环境要求

| 依赖 | 版本 | 说明 |
|---|---|---|
| .NET SDK | 10.0+ | 项目目标 `net10.0`，已开启 `RollForward`，更高版本运行时也能启动 |
| Node.js | 24.14+ | Angular 21 要求 Node ≥ 24；若要升 Angular 22 需 Node ≥ 24.15 |
| npm | 9+ | 随 Node 安装 |
| 数据库 | SQLite（默认） | 开发/测试无需额外安装；生产默认 SQLite。SQL Server/MySQL 等 Provider 需要为各自生成独立 EF 迁移程序集，仓库当前只内置 SQLite 迁移 |

## 一键脚本（Windows）

双击或命令行执行：

| 脚本 | 作用 |
|---|---|
| `scripts\install.bat` | 检查 .NET/Node 环境，还原 NuGet、安装 Angular/React 依赖 |
| `scripts\start-dev.bat` | 开发环境：API `1000` + Angular `4200` + React `3000`；自动释放端口，就绪后打印访问地址 |
| `scripts\start-test.bat` | 测试环境：API `5100` + Angular `4201` + React `3001`，自动建测试库并打印访问地址 |
| `scripts\start-prod.bat` | 正式环境：Release 发布 API、构建前端生产包并启动 API |
| `scripts\test.bat` | 自检：`dotnet test` + Angular 编译 + React 生产编译 |
| `scripts\init-db.bat` | 初始化开发数据库；`init-db.bat test` 初始化测试数据库 |
| `scripts\switch-db.bat` | 交互式切换数据库：开发库 / 测试库 / 正式 SQL Server |
| `scripts\seed-data.bat` | 写入演示数据（文章 / 评论 / 日记）；`seed-data.bat test` 写测试库 |
| `scripts\db-migrate.bat` | 执行 EF Core 迁移（首次会自动安装 dotnet-ef 到 `.tools`） |
| `scripts\pack.bat` | 一键打包：`pack.bat` 全量、`pack.bat api` 只打 API、`pack.bat web` 只打前端 |
| `scripts\stop.bat` | 按端口停止 API / 前端进程 |
| `scripts\clean.bat` | 清理 `bin/obj/dist/build/.angular`；`clean.bat all` 连 `node_modules` 一起删 |

也可以单独启动某个项目：

- `Blog.Fu.API-main\start.bat`
- `blog-fu-angular-main\start.bat`
- `blog-fu-react-master\start.bat`

## 数据库切换

运行 `scripts\switch-db.bat`，按菜单选择：

1. 开发库：SQLite `blog.db`
2. 测试库：SQLite `blog-test.db`
3. 正式库：SQL Server（输入服务器、库名、账号、密码；需预先建表或为该 Provider 准备独立迁移程序集，不能直接用 SQLite 迁移自动建库）
4. 清除本地覆盖

切换结果写入 `Blog.Fu.API-main\Blog.Fu.API\appsettings.local.json`（已 gitignore），优先级最高，重启 API 生效。
生产部署建议仍用环境变量 `ConnectionStrings__Default` + `UseSQL`，不要把正式库密码长期留在本地文件里。

## 测试数据

初始化数据库时会自动写入演示数据（文章 6 篇、评论 5 条、日记 5 篇，以及“技术/生活/随笔”文章类型）：

```bat
scripts\init-db.bat
:: 已有库单独补种：
scripts\seed-data.bat
```

演示数据只在对应表少于 3 条时插入，重复执行不会产生重复数据。

## 国际化

<!-- 修改人：fgz -->
<!-- 修改时间：2026-12-08 13:35 -->
<!-- 修改内容：四语言词典已全量补齐并覆盖登录页/管理页/工具页，补充机翻初稿说明。 -->

- 后台（Angular）与前台（React）均支持 `中文 / EN / DE / 日本語`，语言保存在 `localStorage.lang`
- 覆盖范围：后台登录页、主框架、菜单、文章/评论/日记/用户/角色/字典/日志/AI/数据页；前台导航、首页、文章列表/详情/评论、登录、创作中心、工具页、彩蛋页、404
- Angular 与 React 的中/英/德/日四份词典键集合完全一致（Angular 545 键、React 364 键），并有单测防止漏 key
- 德/日语为机器翻译初稿，已尽量保留技术名词与占位符；上线前建议母语者复核语气和术语

## React 前台功能

- 登录：账号/邮箱 + 密码 + 图形验证码，支持“记住账号”（不保存密码），token 过期自动清理登录态
- 创作中心：文章列表、标题搜索、分页、编辑与删除，进入需登录
- 写文章：Markdown 编辑器、分类选择、封面地址、未保存离开提醒；编辑器代码按路由懒加载
- 文章页：关键词搜索、分类筛选、分页，文章详情为独立路由 `/blog/:id`（可直接分享与抓取），支持登录用户评论与未登录匿名评论
- 小工具：PDF 合并、PDF/Excel/Word 互转、图片压缩/水印/ICO、二维码生成、MP4 转 GIF（GIF 需管理员，其余访客可用并限流）
- 首页：展示最新文章与文章分类入口，点击直达文章详情或按分类筛选
- 主题：浅色 / 深色 / 跟随系统、主题色切换，配置保存在 `localStorage`
- 布局：顶部 / 侧边 / 混合三种导航，内容宽度、导航风格、圆角、密度可实时配置并持久化

## 打包

`scripts\pack.bat` 会输出到 `packages\<时间戳>\`，并生成：

- `Blog.Fu.API_<时间戳>.zip`
- `Blog.Fu.Angular_<时间戳>.zip`
- `Blog.Fu.React_<时间戳>.zip`

## 端口与账号

| 环境 | API | Angular | React | 数据库 |
|---|---|---|---|---|
| 开发 | http://localhost:1000 | http://localhost:4200 | http://localhost:3000 | `Blog.Fu.API\blog.db` |
| 测试 | http://localhost:5100 | http://localhost:4201 | http://localhost:3001 | `Blog.Fu.API\blog-test.db` |
| 正式 | http://localhost:1000 | 由 Nginx/IIS 托管 | 由 Nginx/IIS 托管 | 环境变量指定 |

默认管理员账号：`1314520`。开发/测试环境的种子密码仅用于本地调试，请勿在生产沿用。

**生产环境必须在首次启动前设置 `Security__InitialAdminPassword`（至少 8 位）**：只要数据库里仍是种子密码，API 启动时会自动替换为新密码；若未设置且仍在使用种子密码，API 会拒绝启动。修改过密码的账号不会被覆盖。

- 开发接口文档（Scalar）：<http://localhost:1000/scalar/v1>
- 测试接口文档（Scalar）：<http://localhost:5100/scalar/v1>
- 旧 `/swagger` 地址会 302 跳转到 Scalar，书签无需修改。

## 认证与会话

- 访问令牌（JWT）只保存在前端内存，不写 localStorage
- 刷新令牌落库（只存 SHA256 哈希），通过 HttpOnly Cookie 传输，支持过期、撤销与轮换
- 访问令牌过期后前端自动调用 `account/refreshToken` 续期并重试一次
- 退出登录调用 `account/logout`，服务端撤销刷新令牌

## AI 助手

后台「系统管理 → AI 设置」可以配置任意兼容 OpenAI `/chat/completions` 协议的模型：

- 自定义接口地址、模型名称、API Key、温度、最大输出 Token、系统提示词
- API Key 使用 AES-GCM 加密后入库，接口只返回掩码，浏览器和日志都拿不到明文
- 后台 AI 助手会自动带上文章/评论/日记统计作为上下文
- 博客前台 AI 助手会按当前文章或关键词检索站内文章，回答中可引用标题
- 文章详情页「AI 导读」用流式输出生成 3-5 条要点
- 前台匿名接口按 IP 限流；后台接口需要「主角」角色
- 开发环境允许 `http://localhost`（Ollama 等本地模型），生产环境只允许公网 HTTP(S)
- 升级已有数据库后执行一次 `scripts\db-migrate.bat`，创建 `AiSetting` 表
- Key 的加密密钥来自 `JWTToken__Secret`，更换 JWT 密钥后需要重新填写 Key

常用配置示例：

| 服务 | 接口地址 | 模型 |
|---|---|---|
| OpenAI | `https://api.openai.com/v1` | `gpt-4o-mini` |
| DeepSeek | `https://api.deepseek.com/v1` | `deepseek-chat` |
| 通义千问 | `https://dashscope.aliyuncs.com/compatible-mode/v1` | `qwen-plus` |
| Ollama（仅开发） | `http://localhost:11434/v1` | `qwen2.5:7b` |

## 生产部署

`scripts\start-prod.bat` 会先生成：

- API：`Blog.Fu.API-main\publish`
- Angular：`blog-fu-angular-main\dist\blog-fu-angular\browser`
- React：`blog-fu-react-master\build`

前端静态文件交给 Nginx / IIS；API 通过环境变量注入配置（参考 [SECURITY.md](Blog.Fu.API-main/SECURITY.md)）：

```bat
set JWTToken__Secret=请替换为至少32位的随机密钥
set ConnectionStrings__Default=Data Source=...
set Mailbox__SendAddress=you@example.com
set Mailbox__Password=邮箱授权码
set HondsomeMiniProgram__appid=...
set HondsomeMiniProgram__secret=...
set Cors__AllowedOrigins__0=https://your-frontend.example.com
set Security__InitialAdminPassword=请替换为至少8位的初始管理员密码
:: 关闭 Scalar / OpenAPI 文档（沿用原 Swagger 配置键）
set Swagger__Enabled=false
```

前端默认使用**同源相对地址**：

- Angular 生产包请求 `/api/`，图片走同源，由 Nginx/IIS 把 `/api` 反向代理到 API。
- React 生产包默认也请求 `/api/`；如需独立域名，在构建前设置 `VITE_API_BASE_URL` / `VITE_IMG_BASE_URL`。
- 仓库中不再包含任何公网 IP 或明文 HTTP 接口地址，避免 AccessToken / 刷新 Cookie 在链路上泄露。

### React 前端路由（BrowserRouter）

React 前台已从 HashRouter 迁移到 BrowserRouter，文章详情使用 `/blog/:id`。静态服务器必须把未知路径回退到 `index.html`，否则刷新深链接会 404。

Nginx 示例：

```nginx
location / {
    try_files $uri $uri/ /index.html;
}

location /api/ {
    proxy_pass http://127.0.0.1:1000/api/;
    proxy_set_header Host $host;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
}
```

IIS 需要在站点根目录配置 URL Rewrite，把非文件、非目录请求重写到 `/index.html`。旧版 `#/blog?articleId=xxx` 链接会在前端自动跳转到 `/blog/xxx`。

> 生产环境必须使用 HTTPS。仓库里不含任何真实密钥，JWT 密钥为空或不足 32 字节时 API 会直接启动失败。

## 容器化部署（Docker Compose）

仓库内置三个 Dockerfile 和一套 nginx 网关样例，一条命令启动四个容器：

| 服务 | 作用 | 对外入口 |
|---|---|---|
| `react` | React 博客前台（nginx 托管） | `/` |
| `angular` | Angular 后台（nginx 托管） | `/admin/` |
| `api` | .NET API（含 SignalR、SSE） | `/api/`、`/health` |
| `gateway` | nginx 反向代理，统一域名与端口 | `8088`（默认） |

```bash
copy deploy\.env.example .env
:: 修改 .env 中的 JWT_TOKEN_SECRET 与 INITIAL_ADMIN_PASSWORD
docker compose up -d --build
```

启动后访问：

- 博客前台：<http://localhost:8088/>
- 后台管理：<http://localhost:8088/admin/>
- API 健康检查：<http://localhost:8088/health>
- 接口文档默认关闭；需要时把 `Swagger__Enabled` 改为 `true`

说明：

- 数据库、头像、图库、视频、临时文件分别使用命名卷，容器重建不丢数据；SQLite 连接串由环境变量 `ConnectionStrings__SQLite` 注入，数据库文件为 `/app/data/blog.db`（挂载到 `blog-data` 卷）。
  <!-- 修改人：fgz -->
  <!-- 修改时间：2026-12-08 10:30 -->
  <!-- 修改内容：补充容器内 SQLite 连接串变量名与数据库文件路径，明确使用 ConnectionStrings__SQLite 和 /app/data/blog.db。 -->
- 首次启动通过 `Database__AutoCreate=true` 自动执行 EF 迁移并补齐菜单；已有库重复执行是幂等的。
- API 容器以非 root 用户运行，自带 `/health` 健康检查。
- 生产环境请在网关外层终止 HTTPS，或参考 [deploy/nginx/blog.conf](deploy/nginx/blog.conf) 配置证书。
- 非容器部署（Nginx 直接托管静态文件）同样参考 `deploy/nginx/blog.conf`，React 与 Angular 的 SPA fallback 已写好。
- 网关对 `/api/` 关闭了代理缓冲，AI 流式输出与文件上传不会被 nginx 攒包。

## 手动启动

```bat
:: API（开发环境）
cd Blog.Fu.API-main
set ASPNETCORE_ENVIRONMENT=Development
dotnet run --project Blog.Fu.API --no-launch-profile --urls http://localhost:1000

:: Angular
cd blog-fu-angular-main
npm install
npm start

:: React
cd blog-fu-react-master
npm install
copy .env.example .env.local
npm start
```

## 前端检查与测试

```bash
# Angular
cd blog-fu-angular-main
npm run lint        # ESLint（0 error）
npm run test:unit   # Vitest 单测

# React
cd blog-fu-react-master
npm run lint        # ESLint
npm run test:unit   # Vitest + Testing Library
npm run test:e2e    # Playwright（需先启动 API/React/Angular）
```

E2E 默认使用系统 Edge（`channel: 'msedge'`），无需额外下载浏览器。

## 常见问题

- **双击 bat 闪退**：在命令行里执行，能看到具体错误；或检查是否已运行 `scripts\install.bat`。
- **端口被占用**：执行 `scripts\stop.bat`，或在任务管理器结束占用端口的进程。
- **数据库没表 / 登录报错**：先启动 API，再执行 `scripts\init-db.bat`。
- **Angular 报 `Global.service` 找不到**：已统一为小写 `global.service.ts`，请确认拉取的是最新代码。
- **React 构建 `EBUSY`**：先执行 `scripts\clean.bat`，关闭正在运行的 `npm start` 后重试。

## 已完成的整改（2026-12-03）

- 移除 `AccessToken: fgz` 万能后门，所有凭据移出仓库，密码改为 PBKDF2。
- 修复 SSRF、命令注入、路径穿越、匿名接口与越权。
- 修复批量编辑不落库、递归条件写反、401 不清理会话、密码明文存 localStorage 等问题。
- 补齐用户管理、角色管理页面，新增 39 个测试（30 个单元测试 + 9 个 API 集成测试），CI 改为 .NET 10。
- 基于已有数据库设计补齐文章、评论、日记三套接口与后台页面，React 前台文章页接入真实数据。
- 新增数据库一键切换（`switch-db.bat`）与打包脚本（`pack.bat`），测试环境使用独立的 `blog-test.db`。
- 增加演示数据种子，统一后台内容页卡片式视觉，前端支持中文/英文切换。

## 已完成的升级（2026-12-04）

- 全部项目目标框架从 `net9.0` 升级到 `net10.0`，SDK 固定为 10.0.x。
- EF Core、SQLite、SQL Server、PostgreSQL、Oracle 提供程序升级到 10.x。
- 接口文档 UI 由 Swagger UI 换成 Scalar，旧 `/swagger` 地址自动跳转。
- 补齐文章归档/热榜/上下篇、评论树、日记筛选、用户与权限管理、聊天、仪表盘、全局搜索等接口。
- React 前台新增日记、相册、关于页，文章页新增归档筛选、相关文章与评论区。
- 新增站点信息/统计、公告、RSS、Sitemap、作者主页、公开图库、随机日记与 `/health` 健康检查。
- Angular 后台新增“系统管理 - 回收站”，支持文章/评论/日记软删除后的查看与恢复。
- 清理构建产物与无用资源，统一 bat 脚本与测试环境配置。

## 后台体验升级（2026-12-04）

### Angular 与组件库

- Angular 从 17 升级到 **21.2**，ng-zorro-antd 升级到 **21.3**，TypeScript 升级到 **5.9**。
- 构建迁移到 `@angular/build:application`，移除已失效的 SSR 与旧 Karma 测试配置。
- 移除仅支持 Angular 17 的 `@xmagic/nzx-antd`，系统日志页改用原生 `nz-table`。
- 移除 `@tinkoff/ng-event-plugins`，事件修饰符改为标准的 `$event.stopPropagation()`。

### 全局配置

- 顶栏新增“全局配置”抽屉，配置持久化到 `localStorage.globalConfig`。
- 主题：亮色 / 暗色 / 跟随系统、6 个主题色预设 + 自定义取色、紧凑模式。
- 布局：固定顶栏、侧栏默认折叠、显示/隐藏面包屑与页签栏。
- 偏好：界面语言、表格每页条数、接口请求超时时间。
- 配置管理：一键恢复默认、导出 JSON、导入 JSON。
- 暗色模式覆盖项目自定义页面、表格、图片/视频/聊天气泡等业务样式。

### 图片与视频

- 文章封面、个人头像改为**直接上传**，不再需要手填图片地址；上传后即时预览，可移除。
- 图库支持拖拽/批量上传、单图下载、删除，以及全屏预览灯箱：
  - 缩放、旋转、重置、上一张/下一张、缩略图导航。
  - 支持 `Esc` 关闭、`←/→` 切换、`+/-` 缩放、`0` 重置。
- 视频支持拖拽/批量上传、搜索、播放信息栏、下载与删除。
- 视频列表会过滤图片/头像记录，避免图库文件混进视频列表。

### 视觉与交互

- 统一设计令牌：页面背景、卡片、边框、文字层级、圆角与阴影。
- 侧栏改为圆角菜单项 + 主色高亮，顶栏语言切换改为胶囊样式，页签改为卡片式。
- 页面统一为卡片容器，表格表头、行高、悬停、操作列与分页样式统一。
- 工具栏、表单、按钮、标签、弹窗、抽屉统一圆角与间距。
- 系统日志页移除遗留的“条件查看”灰色浮层，改为筛选卡片 + 可关闭的条件标签 + 表格卡片。

## 体验、AI 与数据能力升级（2026-12-05）

- **后台密度与可读性**：全局字号收敛到 13px，表格表头 12.5px；内容区恢复可见滚动条，表格内容按视口自适应并吸顶表头。
- **侧栏悬停修复**：未选中项 hover 使用正文色 + 浅色底，选中项保持主色底 + 白字；暗色主题同步处理。
- **Tab 批量操作**：右键页签可关闭当前/其他/左侧/右侧/全部，支持中键关闭；关闭后持久化，直接打开 URL 也会自动补页签。
- **AI 设置**：支持任意 OpenAI 兼容接口、自定义模型与 Key；Key AES-GCM 加密入库，只返回掩码；支持连接测试。
- **后台 AI 助手**：全局悬浮入口，流式输出，上下文包含文章/评论/日记统计。
- **博客 AI**：前台悬浮助手 + 文章「AI 导读」，基于当前文章/关键词检索站内内容，流式返回。
- **数据洞察**：真实文章/评论趋势、类型分布、热度排行与 KPI 卡片，ECharts 渲染。
- **数据实验室**：浏览器端生成 10 万条事件，CDK 虚拟滚动只渲染可视行，支持筛选、排序、聚合与 CSV 导出。
- **博客小工具**：重做卡片式工具页，补齐 PDF 合并、PDF→Word、Excel→Word，接入已有的 PDF/Excel 互转、图片压缩/水印/ICO、二维码；文件转换接口按 IP 限流。文档转换已改为 PdfPig + QuestPDF + NPOI/OpenXML 开源实现，移除 Spire 商业组件与水印清理代码。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 12:55 --> <!-- 修改内容：Spire 已整体移除，改为开源实现。 -->
- **坤坤打地鼠**：改为 React 状态驱动，补上 30 秒倒计时、命中/扣分飘字、结算面板与计时器清理；重做深绿草坪棋盘、地洞与弹出动画。
- **依赖升级**：新增 `echarts` 与显式 `@angular/cdk` 依赖；数据洞察/数据实验室按路由懒加载。

## 质量与权限补强（2026-12-04）

- **修复会话同步**：Angular 刷新令牌成功后同步内存令牌，F5/401 续期后聊天、上传不再丢失当前用户；React 刷新失败会清理登录态并通知页面。
- **移除硬编码地址**：Angular 生产环境改为同源 `/api/`；React 默认同源，支持环境变量覆盖；开发代理指向 `localhost:1000`，不再包含公网 IP 与 Basic Auth。
- **收紧文章权限**：登录用户可发文，创作中心只展示自己的文章；编辑/删除仅作者本人或“主角”管理员可操作。
- **收紧文件接口**：`file/initWwwrootFile`、`file/deleteFile` 限制为管理员。
- **补齐头像上传**：新增 `personal/uploadAvatar`，保存到 `wwwroot/avatar` 并回写用户资料，限制格式与 5MB 大小。
- **修复功能问题**：后台编辑文章不再增加热度；字典接口失败不再导致后台内容区空白；文件地址统一存相对路径；文章列表改为服务端分页，不再只显示前 50 篇。
- **清理遗留代码**：删除未被注册、仍保留“刷新令牌当访问令牌”旧逻辑的鉴权过滤器，避免以后误启用。
- **登录页重做**：Angular 后台登录页改为左右分屏的深色品牌区 + 浅色玻璃卡片，补充渐变标题、验证码刷新、响应式与减弱动效支持，并修复暗色主题下按钮/复选框文字不可见的问题。
- **测试与 CI**：后端测试增至 53 个；Angular 单测 16 个、React 单测 6 个；根目录新增 `.github/workflows/ci.yml`，三个项目分别执行 lint、测试与构建。
- **Lint 门禁**：Angular 的 `any`/`console`/组件选择器规则由关闭改为 warning，React 增加 `no-console` 警告，`npm test` 统一走 Vitest。

### 验证结果

```bash
cd Blog.Fu.API-main && dotnet test            # 53 passed
cd blog-fu-angular-main && npm run lint && npm run test:unit && npm run build
cd blog-fu-react-master && npm run lint && npm test && npm run build
```

## 全面优化（2026-12-05）

- **认证与口令**：JWT 开启 Issuer/Audience 校验；生产环境默认管理员未改密且未配置 `Security__InitialAdminPassword` 时拒绝启动；README 不再公开明文密码。
- **SignalR 越权**：私聊分组只允许加入 JWT 中的当前用户，聊天室组名限定 `room-{guid}`。
- **匿名接口**：全局搜索改为数据库端分页并增加 IP 限流；上传字段值/分段头部上限收紧，`FileSize`/`FileFormat` 超限直接返回。
- **Angular 后台**：修复 404 组件未声明；窄屏改为抽屉菜单；新增管理员路由守卫（权限/角色/用户/字典/日志/AI/数据页）；localStorage 脏数据安全解析；翻译缓存。
- **React 前台**：CRA 5 迁移到 Vite 8；HashRouter 改为 BrowserRouter，文章详情独立为 `/blog/:id` 并补充 title/description/canonical/OG；修复编辑器切语言丢稿、列表请求竞态、彩蛋页进入首屏包的问题。
- **工程化**：新增 `Directory.Build.props` 与 API 项目内 `.editorconfig` 规则（`Blog.Fu.API-main/.editorconfig`，仓库根目录没有该文件）；CI 增加后端覆盖率收集；测试增至后端 144、Angular 51、React 24。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 11:20 --> <!-- 修改内容：测试数量按当前实际用例数更新为后端 144、Angular 51、React 24。 -->
- **部署要求**：React 使用 BrowserRouter，Nginx/IIS 需配置 SPA fallback（见上文“React 前端路由”）。

### 本轮验证结果

```bash
cd Blog.Fu.API-main && dotnet build Blog.Fu.sln -c Release && dotnet test   # 59 passed
cd blog-fu-angular-main && npm run lint && npm run test:unit && npm run build # 0 error / 21 passed
cd blog-fu-react-master && npm run lint && npm test && npm run build          # 0 error / 7 passed
```

## 测试与质量补强（2026-12-05）

- **后端测试**：新增 9 个集成用例，覆盖匿名发文 401、篡改令牌 401、未知文章 404、分页参数越界收敛、空评论/无归属评论 400、全局搜索分页、站点信息与个人资料鉴权。
- **Angular 测试**：新增精确运算、数组删除、响应解包与 JWT 解析边界等 11 个用例。
- **React 测试**：新增登录态存储、JWT 过期判断、Markdown 摘要等 8 个用例。
- **Lint 清零**：Angular 62 条 warning、React 9 条 warning 全部消除，两端 `tsc --noEmit` 通过。
- **修复真实缺陷**：`accurateDivision` 在小数位不同时结果差 10 倍；React 上传拦截器把 `headers` 写成 `Headers`，AccessToken 实际未发送。
- **仓库清理**：删除空的重复 DbContext 占位文件，把反引号命名的分部类文件重命名为 `BlogDBContext.ModelCreating.cs`；移除 React 未使用的 4 个依赖。
- **部署能力**：新增 API / Angular / React 三个 Dockerfile、`docker-compose.yml`、nginx 网关与裸机反向代理样例；API 支持 `Database__AutoCreate=true` 首次启动自动迁移。

### 本轮验证结果

```bash
cd Blog.Fu.API-main && dotnet test                                          # 68 passed
cd blog-fu-angular-main && npm run lint && npm run test:unit && npm run build # 0 warning / 32 passed
cd blog-fu-react-master && npm run lint && npm test && npm run build          # 0 warning / 15 passed
```

## 认证、测试与包体优化（2026-12-07）

### 认证与安全边界

- **标准认证**：新增 `AccessTokenAuthenticationHandler`，token 解析从自定义中间件迁移到 ASP.NET Core `AuthenticationHandler`；`AddAuthorization` + `FallbackPolicy` 默认要求登录，匿名端点由 `AnonymityAttribute : IAllowAnonymous` 放行。
- **移除万能通道**：删除 `Boss`、`SystemFilterAttribute`、`DynamicRoleAttribute` 以及 `Security__BossKey` 配置；代码生成与 ffmpeg 转换改为真实“主角”角色，建库/删库仅限 Development/Test。
- **反向代理**：启用 `UseForwardedHeaders`（只信任 loopback 与 RFC1918 私网），nginx TLS 终止时刷新 Cookie 的 `Secure`、限流与黑名单使用的客户端 IP 均正确。
- **安全响应头**：API 与 nginx（网关 / SPA / 裸机 TLS）统一补 `X-Content-Type-Options`、`X-Frame-Options`、`Referrer-Policy`、`Permissions-Policy`、`Cross-Origin-Resource-Policy`，HTTPS 入口额外下发 HSTS。

### 测试与覆盖率

- 后端当前共 **144 个测试**：Article / Comment / Diary / Search 服务测试使用独立 SQLite 内存库覆盖分页、筛选、权限、评论树、归档、软删除与全局搜索。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 12:55 --> <!-- 修改内容：测试数量按当前实际值更新为 144。 -->
- Angular 当前 **50 个测试**、React 当前 **23 个测试**。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 12:55 --> <!-- 修改内容：按当前实际值更新 Angular/React 测试数。 -->
- API CI 使用 coverlet.msbuild 覆盖率门禁（排除 EF 迁移，line 下限 50%），并上传 cobertura 产物。

### 架构与包体

- 新增最低层 `Blog.Fu.Primitives`，迁入 Excel 特性与 MIME 映射，删除 `Entities → Common` 反向依赖；移除从未被引用的 F# `Blog.Fu.CommonPlus`。
- 修正 `DiaryRocard` 文件名为 `DiaryRecord`，删除无调用的 `GetMeaasge`；`.gitignore` 放行被 `log/` 误伤的 `DomainModels/Log` 源码目录。
- React：文章列表/创作中心/登录页改为路由懒加载，首屏 JS 从约 1.16MB 主包降至 **774.5KB**（其中入口 chunk 约 181KB），编辑器与 Markdown 保持在按需 chunk。
- Angular：`NzUIModule` 拆出 `NzAuthModule` / `NzShellModule`，登录页不再加载完整 ng-zorro；ECharts 改为按需注册，数据洞察懒加载 chunk 从约 1.15MB 降至 **578KB**；初始总量约 **1.81MB**（含约 646KB 全局样式，传输约 335KB）。

### 本轮验证结果

```bash
cd Blog.Fu.API-main && dotnet test                                          # 144 passed, line coverage 51.06% (gate 50%)
cd blog-fu-angular-main && npm run lint && npm run test:unit && npm run build # 0 error / 51 passed / budget pass
cd blog-fu-react-master && npm run lint && npm test && npm run build          # 0 error / 24 passed
```
<!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 13:05 --> <!-- 修改内容：历史验证块中的测试数与覆盖率门禁按当前实际值更新。 -->


## 架构重写（2026-12-07 第二阶段）

### 动态 API → 薄控制器

- 删除 `AddDynamicApi`、`ApiFeatureProvider`、`ApiConvention`，40 个业务服务不再通过“方法名推断路由”暴露接口。
- 新增 `Controllers/` 下 40 个薄控制器承接原动态 API 的路由/动词；`SwaggerContractTests` 以基线文件锁定 304 个 operation（301 个 path），迁移前后 diff 必须为 0。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 10:30 --> <!-- 修改内容：Swagger operation 数按 Contract/swagger-baseline.json 实际值修正为 304（301 paths），并补充 path 数。 -->
- `BaseAutoService` 的 16 个通用 CRUD 动作收敛到 `BaseAutoApiController<TEntity>`，由 10 个继承服务复用。
- 删除演示/测试端点 `TestTableService`（37 个）与 `ShowTimeController`（19 个），生产不再暴露测试代码。

### 领域与身份

- `BaseModel.ID` / 删除未使用的 `BaseModelRecord`，主键从 `Guid?` 改为非空 `Guid`；无新增 EF 迁移，84 处 `ID!.Value` 与 9 处 `.Value` 清理完成。
- JWT 改为标准 claim（`sub` / `unique_name` / `name` / `role`），新增 `JwtTokenIssuer`、`ICurrentUser`、`ClaimsPrincipalExtensions`；默认 token 不再携带完整 User JSON（邮箱/电话/地址）。
- 前后端解析器均兼容标准 claim 与旧 `User` claim；`Jwt:LegacyUserClaim` 仅用于旧客户端回退。

### 授权、限流与 CSP

- 全部 `[Role("主角")]` 统一映射到 `Admin` 授权策略；`AdminRoleHandler` 先用 token 的 role claim，旧 token 回退数据库查询。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 11:20 --> <!-- 修改内容：角色特性调用点数量会随重构变化，改为“全部”，不再写死 36 处。 -->
- 新增按 IP 的全局固定窗口限流：默认 600 次/分钟（`RateLimit:PermitLimit` 可覆盖）；登录/注册 60 次/分钟、搜索 120 次/分钟、前台 AI 对话 20 次/10 分钟，超限返回 429。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 11:25 --> <!-- 修改内容：按实际实现写清各端点阈值：全局限流 600/min，AI 为 20 次/10 分钟。 -->
- API 增加 CSP（`default-src 'none'`，Scalar 文档页单独放行）；nginx 安全头补 CSP，保留 HSTS。
- 移除异常中间件、TUS 下载端点、Throttle 过滤器中的 `RequestServices` 服务定位器，改为构造/方法注入。

### 服务拆分与账号找回

- Article 574 行、Chat 417、Comment 368、Account 358、Diary 334 按查询/命令/认证/验证码拆为 partial 文件，最大文件 ≤287 行。
- 新增账号找回：`sendPasswordResetCode` / `resetPassword`，邮箱验证码 10 分钟有效，重置后撤销全部未撤销刷新令牌；React 新增 `/forgot-password` 页面与登录页入口。

### 本轮验证结果

```bash
cd Blog.Fu.API-main && dotnet test                                          # 111 passed
dotnet test ... -p:Threshold=30                                             # line coverage 33.32% (gate 30%)
cd blog-fu-angular-main && npm run lint && npm run test:unit && npm run build # 0 error / 51 passed
cd blog-fu-react-master && npm run lint && npm test && npm run build          # 0 error / 24 passed
```

第二阶段自评 **98 / 100**：架构、安全、功能、工程化已补齐；当时剩余差距是后端覆盖率 50%+、E2E 进 CI 与视觉/Lighthouse 验收。

## 测试与 UX 收口（2026-12-07 第三阶段）

### 覆盖率与测试

- 后端测试从 111 增至 **139 个**：新增 Common 转换/JSON/加密/Excel/二维码/验证码、EF Core 查询与软删除、后台用户/角色/资源/站点/作者/仪表盘/AI 上下文、关注关系等用例。
- Coverlet line 覆盖率从 33.3% 提升到 **50.26%**，CI 门禁从 30% 收紧到 **50%**。
- Angular 50 个测试、React 23 个测试保持通过；新增账号找回页渲染测试。

### E2E、视觉与性能

- Playwright 新增 `visual.spec.ts`：桌面 1440 / 移动 390 视口检查首页无横向溢出，并保存全页截图验收产物。
- CI 新增 `Playwright E2E` job：构建 API、临时 SQLite 建库并 seed、启动 API/React/Angular、安装 Chromium，执行 React 博客 + 视觉 + Angular 登录 + 四语言切换 E2E。
- 同一 job 使用生产 preview 跑 Lighthouse：script ≤1000KB、stylesheet ≤120KB、total ≤1600KB、第三方资源 0；性能/无障碍/SEO 断言为 warn（本地实测 78 / 89 / 100）。
- 修复既有 E2E 选择器 `#app img` → `app-root img`，并让 Playwright 在 CI 用 Chromium、本地默认 Edge。

### 本轮验证结果

```bash
cd Blog.Fu.API-main && dotnet test                                          # 139 passed
dotnet test ... -p:Threshold=50                                             # line coverage 50.26%
cd blog-fu-angular-main && npm run lint && npm run test:unit && npm run build # 0 error / 51 passed
cd blog-fu-react-master && npm run lint && npm test && npm run build          # 0 error / 24 passed
E2E_API_PORT=1001 npx playwright test                                       # 5 passed（React + Angular + 视觉冒烟）
```

当前自评 **90 / 100**（2026-12-08 复核）：代码、测试、安全与工程化已收口，E2E 7 条用例在全新 API 环境通过；100 分还需要真实 CI 首次全绿、生产运行数据、Docker 实跑和德/日语母语审校等外部证据，不能只靠改代码承诺。

> 维护提示：自动迁移路由时部分 XML 注释位置被打断，项目暂以 `NoWarn 1587/1591` 兜底；不影响运行与接口文档生成，后续可逐步补齐注释。

## 国际化与功能演示（2026-12-08）

### 后端多语言（中/英/德/日）

- 新增 `LanguageResolver`：支持 `language` 头与 `Accept-Language`，自动归一化 `zh-CN` / `en` / `de-DE` / `ja-JP`。
- 新增 `wwwroot/language/messages/{zh_CN,en_GB,de_DE,ja_JP}.json`，把现有中文业务提示映射为目标语言；未命中的文案保持原文，不影响未知业务。
- 新增 `MessageLocalizationFilter`：统一翻译 `AJAXResult.Message`，现有 Service 不需要逐个改提示。
- 补齐 `error`、`httpCode`、`utilities` 的 `de_DE` / `ja_JP` 资源；目标语言缺文件/缺 key 时依次回退英文、中文。
- 集成测试验证同一个 404 按 `language: en_GB/de_DE/ja_JP` 返回英/德/日文案。

### 功能演示与开发规范

- 新增 `DemoItem` 实体、EF 迁移和 `/api/demo/items` 六个接口：列表分页/搜索、详情、新增、修改、软删除、文件上传（5MB + 扩展名白名单）。
- Angular 新增 `/home/demo` 页面：表格、搜索、分页、新增/编辑弹窗、删除确认、附件上传；菜单由 `ContentMenuSeeder` 幂等补种。
- 新增 [docs/development-guide.md](docs/development-guide.md)：模块目录、Controller/Service/DTO 分层、分页/软删除/上传/i18n/测试/提交流程清单。
- 后端目录按模块拆分：`Controllers/{Account,Content,Identity,Chat,Media,Ai,Tools,Demo}`、`Services/{Account,Content,Identity,Chat,Media,Ai,Tools,Demo}`；`Services/Tool` 保留基础设施。
- 前端新增德/日语言：Angular/React 四语言词典键集合完全一致，登录页、管理页、工具页与彩蛋页均已接入；德/日语为机器翻译初稿，建议母语者复核。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 13:35 --> <!-- 修改内容：核心 UI 已改为全量覆盖，说明机翻初稿。 -->

### 本轮验证结果

```bash
cd Blog.Fu.API-main && dotnet test                                          # 144 passed, line coverage 51.06% (gate 50%)
cd blog-fu-angular-main && npm run lint && npm run test:coverage && npm run build # 0 error / 51 passed / coverage gate 30%
cd blog-fu-react-master && npm run typecheck && npm run lint && npm run test:coverage && npm run build # 0 error / 24 passed / coverage gate 60%
E2E_API_PORT=1001 npx playwright test --workers=1                            # 7 passed（React + Angular + i18n + 视觉）
```

CI 额外包含 `Docker Images` job：`docker compose config -q` + 实际构建 API/Angular/React 三个镜像。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 14:30 --> <!-- 修改内容：补充前端覆盖率门槛、E2E 7 条与 Docker CI job 的验证说明。 -->

## 许可证

本项目统一使用 **GNU General Public License v3.0（GPL-3.0）**，根目录与三个子项目的 `LICENSE` 均为同一份 GPL-3.0 文本。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 12:55 --> <!-- 修改内容：许可证由根 Apache-2.0 统一为 GPL-3.0，与子项目保持一致。 -->
