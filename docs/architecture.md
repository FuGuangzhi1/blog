# 架构说明

简体中文 | [English](architecture.en.md)

## 1. 系统上下文

```mermaid
flowchart LR
    U[浏览器用户] --> R[React 博客前台 :3000]
    A[管理员] --> G[Angular 后台 :4200]

    R -->|HTTP / JSON| API[.NET 10 Web API :1000]
    G -->|HTTP / JSON| API

    API --> DB[(SQLite 默认<br/>SQL Server 需独立迁移)]
    API --> CACHE[(MemoryCache / Redis 可选)]
    API --> FS[wwwroot 文件与视频]
    API --> EXT[SMTP / 微信 / 钉钉 等外部服务]
```

## 2. 后端分层

<!-- 修改人：fgz -->
<!-- 修改时间：2026-12-08 10:30 -->
<!-- 修改内容：动态 API（Service + IAutoApi）已删除，按代码现状改为 40 个薄控制器（含 BaseAutoApiController 泛型基类）。 -->
<!-- 修改人：fgz -->
<!-- 修改时间：2026-12-21 18:20 -->
<!-- 修改内容：新增标签、友链、订阅与 AI 内容生成控制器，薄控制器数量更新为 44 个。 -->
<!-- 修改人：fgz -->
<!-- 修改时间：2026-12-24 11:00 -->
<!-- 修改内容：新增生活助手、面试刷题、AI 模拟面试与系统状态控制器，薄控制器数量更新为 48 个。 -->

```mermaid
flowchart TB
    subgraph API[Blog.Fu.API]
        C["薄控制器<br/>48 个 Controller（含 BaseAutoApiController 泛型基类）"]
        F[过滤器<br/>鉴权 / 角色 / 限流 / 黑名单]
        M[中间件<br/>异常 / 结果 / 认证 / 日志]
        S[业务服务<br/>Article / Comment / Chat / Exam ...]
        T[工具服务<br/>JWT / 刷新令牌 / 邮件 / PDF]
    end

    subgraph CORE[Blog.Fu.EFCore]
        CTX[BlogDBContext]
        REPO[EFCoreRepository]
        INT[拦截器<br/>审计 / SQL 日志]
        MIG[EF Core 迁移]
    end

    subgraph ENT[Blog.Fu.Entities]
        E[实体 / DTO]
    end

    subgraph PRI[Blog.Fu.Primitives]
        P[Excel 特性 / MIME 映射]
    end

    subgraph COM[Blog.Fu.Common]
        H[Helper<br/>安全 / 文件 / 图像 / 邮件 / Redis]
    end

    C --> S
    F --> S
    S --> REPO
    REPO --> CTX
    CTX --> ENT
    S --> H
    API --> COM
    ENT --> PRI
    COM --> PRI
```

<!-- 修改人：fgz -->
<!-- 修改时间：2026-12-08 12:55 -->
<!-- 修改内容：记录领域层解耦、Angular standalone 与文档转换依赖替换，按当前代码现状更新架构约束。 -->

当前分层约束：

- `Blog.Fu.Entities`、`Blog.Fu.Common`、`Blog.Fu.EFCore` 不再引用 `Microsoft.AspNetCore.App`。`AJAXResult` 与 `IFormFile` 扩展已上移到 `Blog.Fu.API`；EF 审计拦截器通过 `IAuditUserContext` 抽象获取当前用户，Web 实现留在 API 层。
- Angular 后台已完成 standalone 迁移：不再有 `AppModule`/feature `NgModule`，路由使用 `provideRouter` + `loadComponent` 懒加载。
- PDF/Word/Excel 转换使用 PdfPig、QuestPDF、NPOI 与 OpenXML，不再依赖 Spire 商业组件。

## 3. 认证流程

```mermaid
sequenceDiagram
    participant B as 浏览器
    participant A as API
    participant D as 数据库

    B->>A: POST /api/v1/account/loginNeedVerificationCode
    A->>D: 校验用户 + PBKDF2 密码
    A->>D: 写入 RefreshToken(SHA256 哈希)
    A-->>B: AccessToken(JSON) + refresh_token(HttpOnly Cookie)
    Note over B: AccessToken 只存内存

    B->>A: 业务请求 + AccessToken 头（SignalR 用 access_token 查询参数）
    Note over A: AccessTokenAuthenticationHandler 校验 JWT<br/>FallbackPolicy 默认要求登录<br/>AnonymityAttribute 放行公开端点
    alt AccessToken 过期
        A-->>B: 401 + ExpireIn
        B->>A: POST /api/v1/account/refreshToken (Cookie)
        A->>D: 校验旧令牌并轮换
        A-->>B: 新 AccessToken + 新 Cookie
        B->>A: 重试原请求
    end

    B->>A: POST /api/v1/account/logout
    A->>D: 撤销 RefreshToken
    A-->>B: 清除 Cookie
```

## 4. 核心数据模型

```mermaid
erDiagram
    User ||--o| PassWord : has
    User ||--o{ UserRole : has
    Role ||--o{ UserRole : grants
    Role ||--o{ RoleResource : owns
    Resource ||--o{ RoleResource : assigned
    User ||--o{ Article : writes
    DataDictionary ||--o{ Article : type
    Article ||--o{ Comment : contains
    User ||--o{ Comment : writes
    Comment ||--o{ Comment : replies
    User ||--o{ RefreshToken : owns
    ChatRoom ||--o{ ChatRoomMessage : contains
    User ||--o{ ChatRoomMessage : sends
    QuestionLibrary ||--o{ ExamQuestion : contains
    ExamQuestion ||--o{ Answer : contains
```

## 5. 部署拓扑

```mermaid
flowchart LR
    N[Nginx / IIS] -->|静态文件 + SPA fallback| WEB[Angular dist / React build]
    N -->|/api 反向代理| API[Blog.Fu.API]
    API --> DB[(SQLite 默认)]
    API --> FILE[上传目录 / wwwroot]
```

生产环境要求：

- HTTPS 终止在 Nginx/IIS；API 最先启用 ForwardedHeaders（仅信任 loopback 与 RFC1918 私网），确保 `Request.IsHttps`、客户端 IP 与刷新 Cookie 的 `Secure` 正确
- API 与 nginx 统一输出 `X-Content-Type-Options`、`X-Frame-Options`、`Referrer-Policy`、`Permissions-Policy`、`Cross-Origin-Resource-Policy`；HTTPS 入口加 HSTS
- 环境变量注入 `JWTToken__Secret`、`JWTToken__Issuer`、`JWTToken__Audience`、`ConnectionStrings__SQLite` 或 `ConnectionStrings__SQLServer`、`Mailbox__*`、`Security__InitialAdminPassword` 等
- React 前台使用 BrowserRouter，静态服务器需把非文件请求回退到 `index.html`
- 启动前执行 `scripts\db-migrate.bat` 或由发布流程执行迁移

## 6. 模块目录与国际化

- 后端按模块分目录：`Controllers/{Account,Content,Identity,Chat,Media,Ai,Tools,Demo}`、`Services/{Account,Content,Identity,Chat,Media,Ai,Tools,Demo}`；`Services/Infrastructure` 放基础设施。
- 新业务参考 `Controllers/Demo/DemoItemController.cs` + `Services/Demo/DemoItemService.cs` + `DtoModels/Demo`，详细规范见 `docs/development-guide.md`。
- 后端多语言由 `LanguageResolver` + `MessageLocalizationFilter` 处理：`language` 头/Accept-Language → `zh_CN` / `en_GB` / `de_DE` / `ja_JP`，资源在 `wwwroot/language`；缺省回退英文、中文。
- 前端 Angular/React 均支持中/英/德/日切换，未翻译 key 回退英文。
