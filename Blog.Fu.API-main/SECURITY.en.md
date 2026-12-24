# Security Notes

English | [简体中文](SECURITY.md)

This document records the 2026-12-03 security remediation and the secret rotations that **you must complete manually** before deployment.

> 2026-12-10 security update: old commits previously contained DingTalk test application credentials, and the related deprecated integration code has been removed. If that application was ever deployed or is still in use, immediately rotate the token / AES Key / corpId in the DingTalk console and clean up environments deployed from old commits.

## 1. Secret Rotation Required Before Deployment

The repository history previously committed the following real credentials. Removing them from code **does not** make them invalid; they must be regenerated on the corresponding platform:

| Credential | Location | Action |
|---|---|---|
| JWT Secret | Former `appsettings.json` | Generate a random value of at least 32 bytes and configure it via `JWTToken__Secret` |
| SQL Server `sa` password | Former connection string | Change the database password and configure `ConnectionStrings__SQLServer` |
| QQ Mail SMTP authorization code | Former `Mailbox:Password` | Revoke the old code in the QQ Mail console, generate a new one and configure `Mailbox__Password` |
| WeChat Mini Program AppSecret | Former `HandsomeMiniProgram:secret` | Reset it in the WeChat Open Platform and configure `HandsomeMiniProgram__secret` |
| WeCom bot key | Former `WeChatService.Send` | Remove the old key from the group bot settings and configure `WeChat__WorkRobotKey` |
| Developer emergency key (former `TheKey` / `Security__BossKey`) | Former `appsettings.json` | Fully removed; after standard authentication went live no master key is provided, and admin operations must log in with a real "主角" account |

<!-- Modified by: fgz -->
<!-- Modified at: 2026-12-08 10:30 -->
<!-- Change: Removed historical public IP addresses and replaced them with the text description "former public deployment host" so the repository no longer contains public IPs. -->

If an instance on the former public deployment host is still running, take it offline or change the configurations above immediately before redeploying.

## 2. Startup Configuration

Non-development environments no longer ship any built-in secrets; the application validates the JWT secret length at startup (shorter than 32 bytes fails to start). Environment variable injection is recommended:

```bash
export JWTToken__Secret="$(openssl rand -base64 48)"
export ConnectionStrings__SQLServer="Data Source=...;User ID=...;Password=..."
export Mailbox__SendAddress="you@example.com"
export Mailbox__Password="smtp-auth-code"
export HandsomeMiniProgram__appid="..."
export HandsomeMiniProgram__secret="..."
export Swagger__Enabled="false"
export Cors__AllowedOrigins__0="https://your-frontend.example.com"
```

The development environment (`ASPNETCORE_ENVIRONMENT=Development`) defaults to SQLite (`blog.db`) and a JWT secret intended only for local debugging, so `dotnet run` works directly.

## 3. Issues Fixed in This Round

- Removed the `AccessToken: fgz` master-key backdoor; the `Boss` emergency channel was also removed on 2026-12-07, and all requests now use standard ASP.NET Core authentication and authorization.
- Removed all real credentials from `appsettings.json` / `appsettings.Development.json`, replacing them with empty values or placeholders.
- Removed the `HighConcurrencyTest` endpoint that anonymously read `appsettings.json`.
- The six arbitrary-URL request endpoints in `ShowTimeController` are no longer anonymous and now include SSRF address validation (rejecting loopback, private network, link-local and cloud metadata addresses).
- `FfmpegController` no longer builds commands through `cmd.exe`; it uses `ProcessStartInfo.ArgumentList` with an extension whitelist.
- Fixed path traversal in `FileController.ZipToFile`, `AddVideoBase64`, `BuilderController` and `FileDownload`.
- Passwords changed from unsalted MD5 to PBKDF2-SHA256 (210,000 iterations), with automatic upgrades after successful legacy MD5 logins.
- Captcha answers are no longer sent through the `codeText` response header or logs.
- Added "主角" role checks to user, role, resource, dictionary, IP management, exam, diary, test, ffmpeg and other endpoints.
- API docs (Scalar + OpenAPI) are enabled by default only in development (`Swagger__Enabled` overrides); CORS changed from `AllowAnyOrigin` to an allowlist.
- Rate-limit keys changed from "global method name" to "IP + method", preventing a single hot spot from causing site-wide 429 responses.

## 4. Still Pending (Suggested Follow-up)

- ~~No EF migration files in the database~~ EF Core migrations have been introduced (`Blog.Fu.EFCore/Migrations`); development / testing apply migrations automatically on startup, and production can run `scripts\db-migrate.bat`.
- Entities now define navigation properties, and `BlogDBContext.ModelCreating.cs` configures foreign keys (`HasOne` / `WithMany` / `HasForeignKey`) and explicit indexes (`HasIndex`), so related queries no longer require hand-written joins everywhere. <!-- Modified by: fgz --> <!-- Modified at: 2026-12-08 10:30 --> <!-- Change: The previous statement "entities have no navigation properties or explicit indexes" was outdated; updated to reflect the current EF model with foreign keys and explicit indexes. -->
- Dangerous read/write splitting implementations have been removed; if read/write splitting is needed, use a separate read-only DbContext instead of switching connections inside a command interceptor.
- SignalR authentication supports the `access_token` query parameter fallback (browser WebSocket cannot send custom headers); reverse proxies must avoid logging query strings into access logs.
- Frontend access tokens are now stored in memory, and refresh tokens use HttpOnly cookies with revocation / rotation support; production still requires HTTPS.

## 5. 2026-12-05 Comprehensive Hardening

- Enabled JWT Issuer/Audience validation; startup now requires `JWTToken:Issuer` and `JWTToken:Audience` to be non-empty.
- In production, if the default admin still uses the seed password and `Security__InitialAdminPassword` is not configured, the API refuses to start; the README no longer publishes a plaintext password.
- SignalR `JoinUserGroup` uses only the current user ID from the JWT and forbids joining other users' groups; `AddToGroup` / `SendMessageToGroup` accept only `room-{guid}` group names.
- Global search now uses database-side UNION ALL pagination, with a 50-character keyword limit and IP rate limiting (20 requests / 10 seconds).
- Upload form field values are limited to 64KB and multipart headers to 1MB; `FileSize` / `FileFormat` filters now return immediately when limits are exceeded and support file arrays and case-insensitive extensions.
- The React frontend switched to BrowserRouter with article details at `/blog/:id`; RSS / Sitemap output real article paths.
- React build migrated from CRA to Vite, removing unused Markdown highlighting dependencies; Angular admin gained 404 fixes, mobile drawer menus and admin route guards.

## 6. 2026-12-07 Authentication and Boundary Hardening

- Added `AccessTokenAuthenticationHandler`, moving token parsing from the former `CustomAuthonizationMiddleware` to standard ASP.NET Core authentication; compatibility with the `AccessToken` request header and SignalR `access_token` query parameter is preserved.
- Enabled `AddAuthorization` + `FallbackPolicy`; anonymous endpoints are explicitly allowed via `AnonymityAttribute : IAllowAnonymous`; no master key exists at startup anymore.
- Removed `Boss`, `SystemFilterAttribute` and `DynamicRoleAttribute`: code generation and ffmpeg conversion now use `[Role("主角")]`; database create/delete controllers are allowed only in Development/Test.
- Enabled `UseForwardedHeaders` (trusting only loopback and RFC1918 private networks), so `Request.IsHttps` and refresh cookie `Secure` work correctly when nginx terminates TLS; rate limiting / blacklisting also see the real client IP.
- Added API security response headers (`X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Permissions-Policy`, `Cross-Origin-Resource-Policy`); nginx gateway, SPA and bare-metal TLS configurations updated accordingly, with HSTS at the HTTPS entry point.
- Coverage gates: `dotnet test` uses coverlet.msbuild; after excluding EF migrations, minimum line coverage is 60% and branch coverage 40%; currently 163 backend tests, 76 Angular, 48 React; business APIs uniformly use `/api/v1` with internal rewrite compatibility for legacy `/api`.

## 7. Security Boundaries After the 2026-12-07 Architecture Rewrite

- Removed dynamic APIs and the `Boss` emergency channel; 40 business services became 40 thin controllers, with routes locked by `SwaggerContractTests` (baseline 292 operations; baseline updated after removing obsolete / test routes). <!-- Modified by: fgz --> <!-- Modified at: 2026-12-08 10:30 --> <!-- Change: Unified the operation count to the actual value 304 (301 paths) in Contract/swagger-baseline.json. -->
- Replaced all `[Role("主角")]` with the ASP.NET Core `Admin` authorization policy; the token `role` claim takes precedence, falling back to a database query for legacy tokens. <!-- Modified by: fgz --> <!-- Modified at: 2026-12-08 11:20 --> <!-- Change: The number of role attribute call sites changes with refactoring; changed to "all" instead of hardcoding 36. -->
- JWT now uses standard claims and no longer carries the full User JSON / PII by default; `Jwt:LegacyUserClaim` remains only as a fallback switch for legacy clients.
- Global IP fixed-window rate limiting: default 600 requests/minute (`RateLimit:PermitLimit` overrides); login / registration 60/minute, search 120/minute, public AI chat 20/10 minutes, returning 429 when exceeded. <!-- Modified by: fgz --> <!-- Modified at: 2026-12-08 11:25 --> <!-- Change: Documented actual per-endpoint thresholds: global 600/min, AI 20 per 10 minutes. -->
- API CSP is `default-src 'none'` (Scalar docs page has its own allowance); nginx adds frontend CSP, HSTS and basic security headers.
- Account recovery: email verification codes are valid for 10 minutes, passwords must be at least 8 characters, and all non-revoked refresh tokens for the user are revoked after a successful reset; the send endpoint does not reveal whether an email exists, preventing account enumeration.
- Removed demo endpoints `TestTableService` and `ShowTimeController` to reduce the production attack surface.
