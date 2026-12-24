# Architecture

English | [简体中文](architecture.md)

## 1. System Context

```mermaid
flowchart LR
    U[Browser user] --> R[React blog frontend :3000]
    A[Administrator] --> G[Angular admin panel :4200]

    R -->|HTTP / JSON| API[.NET 10 Web API :1000]
    G -->|HTTP / JSON| API

    API --> DB[(SQLite by default<br/>SQL Server needs separate migrations)]
    API --> CACHE[(MemoryCache / optional Redis)]
    API --> FS[wwwroot files and videos]
    API --> EXT[SMTP / WeChat / DingTalk and other external services]
```

## 2. Backend Layers

<!-- Modified by: fgz -->
<!-- Modified at: 2026-12-08 10:30 -->
<!-- Change: Dynamic API (Service + IAutoApi) was removed; updated to 40 thin controllers based on the current code (including the generic BaseAutoApiController base class). -->
<!-- Modified by: fgz -->
<!-- Modified at: 2026-12-21 18:20 -->
<!-- Change: Added tag, friend link, subscription and AI content generation controllers; thin controller count updated to 44. -->
<!-- Modified by: fgz -->
<!-- Modified at: 2026-12-24 11:00 -->
<!-- Change: Added life assistant, interview study, AI mock interview and system status controllers; thin controller count updated to 48. -->

```mermaid
flowchart TB
    subgraph API[Blog.Fu.API]
        C["Thin controllers<br/>48 Controllers (including generic BaseAutoApiController)"]
        F[Filters<br/>auth / roles / rate limiting / blacklist]
        M[Middleware<br/>exceptions / responses / authentication / logging]
        S[Business services<br/>Article / Comment / Chat / Exam ...]
        T[Utility services<br/>JWT / refresh tokens / email / PDF]
    end

    subgraph CORE[Blog.Fu.EFCore]
        CTX[BlogDBContext]
        REPO[EFCoreRepository]
        INT[Interceptors<br/>auditing / SQL logging]
        MIG[EF Core migrations]
    end

    subgraph ENT[Blog.Fu.Entities]
        E[Entities / DTOs]
    end

    subgraph PRI[Blog.Fu.Primitives]
        P[Excel attributes / MIME mapping]
    end

    subgraph COM[Blog.Fu.Common]
        H[Helpers<br/>security / files / images / email / Redis]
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

<!-- Modified by: fgz -->
<!-- Modified at: 2026-12-08 12:55 -->
<!-- Change: Documented domain-layer decoupling, Angular standalone migration and document conversion dependency replacements; updated architecture constraints to match the current code. -->

Current layering constraints:

- `Blog.Fu.Entities`, `Blog.Fu.Common` and `Blog.Fu.EFCore` no longer reference `Microsoft.AspNetCore.App`. `AJAXResult` and `IFormFile` extensions have moved up to `Blog.Fu.API`; the EF audit interceptor obtains the current user through the `IAuditUserContext` abstraction, with the web implementation kept in the API layer.
- The Angular admin panel has completed its standalone migration: there are no more `AppModule` or feature `NgModule` files; routing uses `provideRouter` + `loadComponent` lazy loading.
- PDF / Word / Excel conversion uses PdfPig, QuestPDF, NPOI and OpenXML, and no longer depends on commercial Spire components.

## 3. Authentication Flow

```mermaid
sequenceDiagram
    participant B as Browser
    participant A as API
    participant D as Database

    B->>A: POST /api/v1/account/loginNeedVerificationCode
    A->>D: Verify user + PBKDF2 password
    A->>D: Store RefreshToken (SHA256 hash)
    A-->>B: AccessToken (JSON) + refresh_token (HttpOnly Cookie)
    Note over B: AccessToken is kept in memory only

    B->>A: Business request + AccessToken header (SignalR uses access_token query parameter)
    Note over A: AccessTokenAuthenticationHandler validates JWT<br/>FallbackPolicy requires login by default<br/>AnonymityAttribute allows public endpoints
    alt AccessToken expired
        A-->>B: 401 + ExpireIn
        B->>A: POST /api/v1/account/refreshToken (Cookie)
        A->>D: Validate old token and rotate
        A-->>B: New AccessToken + new Cookie
        B->>A: Retry original request
    end

    B->>A: POST /api/v1/account/logout
    A->>D: Revoke RefreshToken
    A-->>B: Clear Cookie
```

## 4. Core Data Model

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

## 5. Deployment Topology

```mermaid
flowchart LR
    N[Nginx / IIS] -->|Static files + SPA fallback| WEB[Angular dist / React build]
    N -->|/api reverse proxy| API[Blog.Fu.API]
    API --> DB[(SQLite by default)]
    API --> FILE[Upload directory / wwwroot]
```

Production requirements:

- Terminate HTTPS at Nginx/IIS; the API enables ForwardedHeaders first (trusting only loopback and RFC1918 private networks) to ensure `Request.IsHttps`, client IP and the refresh cookie `Secure` flag are correct.
- API and nginx both emit `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Permissions-Policy` and `Cross-Origin-Resource-Policy`; add HSTS at the HTTPS entry point.
- Inject `JWTToken__Secret`, `JWTToken__Issuer`, `JWTToken__Audience`, `ConnectionStrings__SQLite` or `ConnectionStrings__SQLServer`, `Mailbox__*`, `Security__InitialAdminPassword`, etc. via environment variables.
- The React frontend uses BrowserRouter, so the static server must fall back non-file requests to `index.html`.
- Run `scripts\db-migrate.bat` before startup, or let the release pipeline apply migrations.

## 6. Module Directories and Internationalization

- The backend is organized by module: `Controllers/{Account,Content,Identity,Chat,Media,Ai,Tools,Demo}`, `Services/{Account,Content,Identity,Chat,Media,Ai,Tools,Demo}`; `Services/Infrastructure` holds shared infrastructure.
- For new business modules, refer to `Controllers/Demo/DemoItemController.cs` + `Services/Demo/DemoItemService.cs` + `DtoModels/Demo`; see `docs/development-guide.en.md` for detailed guidelines.
- Backend localization is handled by `LanguageResolver` + `MessageLocalizationFilter`: `language` header / Accept-Language → `zh_CN` / `en_GB` / `de_DE` / `ja_JP`, with resources under `wwwroot/language`; missing entries fall back to English and Chinese.
- Both Angular and React frontends support Chinese / English / German / Japanese switching; untranslated keys fall back to English.
