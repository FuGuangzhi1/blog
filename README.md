# Blog.Fu 全栈博客

个人博客全栈项目：.NET 10 API + Angular 21 后台 + React 19 前台。

架构图与模块说明见 [docs/architecture.md](docs/architecture.md)。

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

```
blog/
├─ Blog.Fu.API-main/        API（Blog.Fu.sln、Blog.Fu.API、Blog.Fu.Test 等）
├─ blog-fu-angular-main/    后台管理（Angular 21 + ng-zorro）
├─ blog-fu-react-master/    博客前台（React 19 + Vite 8 + Ant Design 6）
├─ deploy/                  容器环境变量样例与 nginx 反向代理样例
├─ docker-compose.yml       四容器一键启动（API / Angular / React / 网关）
├─ scripts/                 一键安装 / 启动 / 测试 / 清理脚本
├─ docs/                    架构说明与界面预览图
├─ .github/workflows/       CI（API / Angular / React）
├─ README.md
└─ .gitignore
```

## 环境要求

| 依赖 | 版本 | 说明 |
|---|---|---|
| .NET SDK | 10.0+ | 项目目标 `net10.0`，已开启 `RollForward`，更高版本运行时也能启动 |
| Node.js | 24.14+ | Angular 21 要求 Node ≥ 24；若要升 Angular 22 需 Node ≥ 24.15 |
| npm | 9+ | 随 Node 安装 |
| 数据库 | SQLite（默认） | 开发/测试无需额外安装；生产可切 SQL Server / MySQL 等 |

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
3. 正式库：SQL Server（输入服务器、库名、账号、密码）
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

- 后台（Angular）：顶栏 `中文 / EN` 切换，语言保存在 `localStorage.lang`
- 前台（React）：顶栏 `中文 / EN` 切换，语言保存在 `localStorage.lang`
- 已覆盖：后台主框架、菜单、文章/评论/日记/用户/角色页面；前台导航、首页、文章列表/详情/评论、登录、创作中心、404
- Angular 后台的登录页与旧管理页（字典、日志、聊天、权限等）仍是中文，后续可按同样方式补充词典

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

- 数据库、头像、图库、视频、临时文件分别使用命名卷，容器重建不丢数据。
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
- **博客小工具**：重做卡片式工具页，补齐 PDF 合并、PDF→Word、Excel→Word，接入已有的 PDF/Excel 互转、图片压缩/水印/ICO、二维码；文件转换接口按 IP 限流，输出自动清理 Spire 评估水印。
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
- **工程化**：新增 `Directory.Build.props` 与 `.editorconfig` 根规则；CI 增加后端覆盖率收集；测试增至后端 59、Angular 21、React 7。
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
