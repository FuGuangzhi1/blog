# Changelog

English | [简体中文](CHANGELOG.md)

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow Semantic Versioning.

## [Unreleased]

### Added

- API uses the `/api/v1` version prefix, with internal rewrite compatibility for legacy `/api` paths.
- Extracted inline `HttpClient` usage from 13 Angular admin pages into content / identity / workspace / chat / video service layers.
- Content lifecycle: article drafts / published / scheduled publishing, scheduled auto-publish background service, pinning, manual summaries and SEO descriptions.
- Tag system: tag CRUD, multi-tag articles, tag filtering and tag cloud (`Tag` / `ArticleTag`).
- Full-text search improvements: article list keywords match title, content and tags, returning matched snippets.
- Reader interactions: per-user likes / favorites, My Favorites page, reading history and progress, daily per-visitor heat deduplication.
- Article reading experience: Markdown table-of-contents anchors, top reading progress bar, code block copy, font size adjustment, Markdown export.
- Creation center: Markdown import / export, AI-generated summaries / SEO descriptions / tag suggestions (`/api/v1/aiContent/generate`).
- Comment moderation: sensitive words route comments to pending review, admin approval / rejection, email notifications for new comments / replies.
- Analytics: frontend tracking and admin PV / UV trends, popular pages, referrer sites and device distribution.
- Friend links: admin CRUD and frontend `/links` page.
- Email subscriptions: footer subscription for new article notifications, with emails sent to subscribers when new articles are published.
- Frontend PWA (manifest + Service Worker offline shell) and SEO enhancements (OG / Twitter metadata, JSON-LD).
- New EF Core migration `AddContentFeaturePack` and updated API contract baseline (321 operations).
- Interview study and AI mock interviews: question library / question management, random / wrong-question book / due review, mastery curve and streak statistics; AI generates interview questions / reference answers / key points and evaluates answers (`/api/study`, `/api/aiInterview`).
- Life assistant: personal to-dos (priority / due date / completion / editing) and daily habit check-ins (streaks, last 7 days); new login-required `/life` frontend page (`TodoItem`, `Habit`, `HabitCheckin`, `/api/life`).
- System status monitoring: uptime, memory / GC, database connection and latency, content data volume, AI / email configuration and scheduled publishing task status (`/api/systemStatus`, admin "System Status" page).
- New EF Core migration `AddStudyAndLifeFeatures` and updated API contract baseline (343 operations).
- React frontend chat page: public chat rooms and private messages, contact search, unread counts, read receipts, reconnect and auto-scroll; shares the `/api/v1/hub` SignalR Hub with the Angular admin panel so both clients can exchange messages in real time.
- Angular chat enhancements: connection status hints after disconnect / reconnect, room group re-join, private message read / unread states and read receipts, with times displayed to the minute.

### Security

- Removed the deprecated DingTalk credential integration and the `getHandsomeBoy` easter-egg endpoint.
- Refresh token rotation now uses transactions + conditional updates, detects replay and revokes all active tokens for the user.
- Login now tracks consecutive failures with a 15-minute lockout; refresh cookies are forced Secure outside development / testing.
- Fixed ZIP password conditions, real ZIP extraction, extraction size / entry / path limits; added QR code size and content length limits.
- Generic CRUD controllers require admin and protect audit fields; dangerous operations endpoints are restricted to admin / development-test environments.
- AI key encryption fails closed when the encryption key is missing; streaming request body limits for AI; outbound addresses revalidated at request time.

### Changed

- Backend namespaces / directories aligned: `Services.API` → `Services`, `Services/Tool` → `Services/Infrastructure`, `Defaut` → `Default`, `PassWord` → `Password` (table name remains `PassWord`).
- Removed unused code and packages such as Redis, RabbitMQ, PDFium, Dapper and DbBulk.
- React unified XHR uploads and removed `@ngify/http` / `rxjs`; i18n dictionaries split into per-language files.
- Angular split i18n dictionaries, renamed `uilts` / `commpots`, and added core service and page tests.
- Build warnings cleared; `TreatWarningsAsErrors` covers all C# projects.

### Fixed

- Login IP2Region threw on IPv6 / IPv4-mapped addresses, causing 500 errors.
- Login queries using NoTracking prevented failure counts / password upgrades from persisting.
- Download endpoint threw when files were missing; ZIP extraction failures returned 500.
- Release workflow Angular artifact path, test-environment React Vite variables, Docker gateway `X-Forwarded-Proto` being overwritten.
- SignalR Hub route changed to `/api/v1/hub` with mandatory authentication, fixing chat connection failures caused by version prefix rewriting; added message length validation and backend localized messages.

### Tests / CI

- Backend coverage thresholds raised to line 60% and branch 40%; Angular / React coverage now includes all source files with thresholds.
- CI adds concurrency, least-privilege permissions, Docker runtime smoke tests, Lighthouse category error assertions and frontend startup failure logs.

## [2026-12-08]

### Added

- Full internationalization: 545 keys in Angular, 364 in React; zh/en/de/ja key sets are identical, with unit tests preventing missing keys.
- Login page supports four-language switching; admin pages, tools pages and easter-egg pages use i18n.
- Backend comment listing is admin-only when `articleId` is omitted.
- Production refuses to start when Development/Test fixed JWT secrets are detected.
- Tus uploads are authorized per user; download / delete / query all verify ownership.
- Frontend coverage thresholds: Angular 30%+, React 60%+.
- CI adds Docker image builds, CodeQL, Dependency Review, Dependabot and Release workflows.
- Added Issue/PR templates, SECURITY, CONTRIBUTING and CODEOWNERS.

### Changed

- Angular admin migrated to standalone components with `provideRouter` + `loadComponent` lazy loading.
- Domain layer decoupled: Entities/Common/EFCore no longer reference ASP.NET Core; `AJAXResult` and `IFormFile` extensions moved up to API.
- Excel writing switched from NPOI to ClosedXML and reading to ExcelDataReader; exports unified as `.xlsx`.
- Captcha / PDF-to-image switched from ImageSharp to SkiaSharp.
- PDF to Word/Excel uses PdfPig + OpenXML/ClosedXML.
- Docker database connection string corrected to `ConnectionStrings__SQLite`, so SQLite data actually persists to the `blog-data` volume.
- Playwright E2E uses unprivileged port 5100 in CI with single-worker serial execution.
- License unified as GPL-3.0.

### Fixed

- Container rebuilds losing the database, React AI assistant runtime crashes, home page article cards linking to wrong routes, login open redirects.
- Global rate limiting restored; WeChat login no longer leaks `session_key`; Dashboard/SQLTemplate/menu endpoints now require admin.
- Linux startup failure caused by Swagger XML comment casing.
- `.gitignore` pattern `**/log/` accidentally ignoring the Angular log page source.
- Response stream released early when downloading large files; audit interceptor not writing audit fields on synchronous saves.

### Security

- Removed Spire commercial components and license-bypass code.
- Removed NPOI/ImageSharp and all known high-severity transitive dependencies; `dotnet list package --vulnerable` returns no results.
- Uploads now validate file headers; conversion exceptions no longer return raw library exception text.

## [2026-12-07]

### Added

- Thin controller architecture, Swagger route contract tests, backend coverage thresholds, Playwright E2E and Lighthouse budgets.
- Four-container Docker deployment, nginx gateway, security response headers and demo data seeding.
