# Blog.Fu Full-Stack Blog

English | [简体中文](README.md)

[![CI](https://github.com/FuGuangzhi1/blog/actions/workflows/ci.yml/badge.svg)](https://github.com/FuGuangzhi1/blog/actions/workflows/ci.yml)
[![CodeQL](https://github.com/FuGuangzhi1/blog/actions/workflows/codeql.yml/badge.svg)](https://github.com/FuGuangzhi1/blog/actions/workflows/codeql.yml)
[![License: GPL-3.0](https://img.shields.io/badge/License-GPL--3.0-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-21-DD0031)](https://angular.dev/)
[![React](https://img.shields.io/badge/React-19-61DAFB)](https://react.dev/)

Personal full-stack blog project: **.NET 10 API + Angular 21 Admin + React 19 Frontend**.

- Architecture: [docs/architecture.md](docs/architecture.en.md)
- Development guide: [docs/development-guide.md](docs/development-guide.en.md)
- Operations / backup / upgrade: [docs/operations.md](docs/operations.en.md)
- API versioning strategy: [docs/api-versioning.md](docs/api-versioning.en.md)
- Contributing: [CONTRIBUTING.md](CONTRIBUTING.en.md) · Security: [SECURITY.md](SECURITY.en.md) · Changelog: [CHANGELOG.md](CHANGELOG.en.md)

## Features

- Content: article drafts / published / scheduled publishing / pinning, multi-tag support, full-text search (title / content / tags), Markdown import and export.
- Reading: table-of-contents anchors, reading progress bar, code block copy, font size adjustment, likes / favorites, reading history, related articles and previous / next navigation.
- AI: frontend AI assistant and article guide, one-click summary / SEO description / tag suggestions in the admin panel.
- Interaction & operations: comment moderation (sensitive words), email notifications, new-article email subscriptions, friend links, RSS / Sitemap.
- Analytics: article / comment trends, PV / UV trends, popular pages, referrer sites and device distribution.
- Experience: four languages (Chinese / English / German / Japanese), light / dark themes, PWA offline shell and SEO structured data.
- Interview prep: question library / question management, random / wrong-question book / due review, mastery and streak statistics, AI mock interviews.
- Life assistant: personal to-do list and daily habit check-ins (streaks, last 7 days).
- System monitoring: uptime, memory / GC, database latency, content scale, AI / email configuration and scheduled publishing task status.

## Screenshots

<p align="center">
  <img src="docs/images/angular-login.png" alt="Angular admin login page" width="49%" />
  <img src="docs/images/angular-dashboard.png" alt="Angular admin dashboard" width="49%" />
</p>

<p align="center">
  <img src="docs/images/react-home.png" alt="React blog home page" width="98%" />
</p>

<p align="center">
  <img src="docs/images/angular-login-mobile.png" alt="Angular admin mobile login page" width="260" />
</p>

### AI and Data

<p align="center">
  <img src="docs/images/angular-ai-settings.png" alt="AI settings" width="49%" />
  <img src="docs/images/angular-analytics.png" alt="Analytics" width="49%" />
</p>

<p align="center">
  <img src="docs/images/angular-data-lab.png" alt="Data lab" width="49%" />
  <img src="docs/images/blog-ai-assistant.png" alt="Blog AI assistant" width="49%" />
</p>

<p align="center">
  <img src="docs/images/blog-ai-summary.png" alt="Article AI guide" width="72%" />
</p>

### Tools

<p align="center">
  <img src="docs/images/blog-tools.png" alt="Blog tools" width="82%" />
  <img src="docs/images/blog-whack-a-mole.png" alt="Whack-a-mole game" width="82%" />
</p>

## Project Structure

```text
blog/
├─ Blog.Fu.API-main/        .NET 10 API (Blog.Fu.sln, Blog.Fu.Test, etc.)
├─ blog-fu-angular-main/    Admin panel (Angular 21 + ng-zorro)
├─ blog-fu-react-master/    Blog frontend (React 19 + Vite 8 + Ant Design 6)
├─ deploy/                  Container environment samples and nginx reverse proxy samples
├─ docker-compose.yml       One-command startup for four containers (API / Angular / React / gateway)
├─ scripts/                 Install / start / test / migration / backup / packaging scripts
├─ docs/                    Architecture, development guide, operations and screenshots
├─ .github/workflows/       CI, CodeQL, Dependency Review, Release
├─ README.md / README.en.md
└─ CHANGELOG.md
```

## Tech Stack

| Layer | Technology |
|---|---|
| API | .NET 10, ASP.NET Core, EF Core 10, SQLite (default) / SQL Server, SignalR, Scalar |
| Testing | MSTest + WebApplicationFactory, Coverlet, Playwright, Vitest |
| Admin | Angular 21 standalone, ng-zorro-antd, ECharts, SignalR |
| Frontend | React 19, Vite 8, Ant Design 6, react-router-dom 6 |
| Tooling | GitHub Actions, CodeQL, Dependabot, Docker Compose, nginx |

## Requirements

| Dependency | Version | Notes |
|---|---|---|
| .NET SDK | 10.0+ | Target framework `net10.0`, `RollForward` enabled |
| Node.js | 24.14+ | Angular 21 requires Node ≥ 24 |
| npm | 9+ | Installed with Node |
| Database | SQLite (default) | No extra installation for development / testing; SQL Server requires migrations generated separately for that provider |

## Quick Start (Windows)

```bat
scripts\install.bat
scripts\start-dev.bat
```

| Script | Purpose |
|---|---|
| `scripts\install.bat` | Check .NET / Node, restore NuGet packages, install dependencies for both frontends |
| `scripts\start-dev.bat` | API `1000` + Angular `4200` + React `3000` |
| `scripts\start-test.bat` | API `5100` + Angular `4201` + React `3001`, with a separate `blog-test.db` |
| `scripts\start-prod.bat` | Publish API in Release, build frontend production bundles and start the API |
| `scripts\test.bat` | `dotnet test` + Angular / React lint, unit tests and builds |
| `scripts\init-db.bat` | Initialize the development database; `init-db.bat test` initializes the test database |
| `scripts\seed-data.bat` | Seed demo articles / comments / diaries; `seed-data.bat test` seeds the test database |
| `scripts\db-migrate.bat` | Apply EF Core migrations (installs dotnet-ef into `.tools` on first run) |
| `scripts\backup.bat` / `restore.bat` | SQLite backup and restore |
| `scripts\pack.bat` | Package API / Angular / React build artifacts |
| `scripts\stop.bat` / `clean.bat` | Stop services by port / clean build artifacts |

## Ports and Accounts

| Environment | API | Angular | React | Database |
|---|---|---|---|---|
| Development | http://localhost:1000 | http://localhost:4200 | http://localhost:3000 | `Blog.Fu.API\blog.db` |
| Test | http://localhost:5100 | http://localhost:4201 | http://localhost:3001 | `Blog.Fu.API\blog-test.db` |
| Production | Behind Nginx / IIS reverse proxy | Hosted by Nginx / IIS | Hosted by Nginx / IIS | Specified by environment variables |

Default admin account: `1314520`. Development / test seed passwords are for local debugging only; do not reuse them in production.

**Before the first production startup, you must set `Security__InitialAdminPassword` (at least 8 characters)**: if the database still uses the seed password, the API replaces it with the new password; if the variable is not set and the seed password is still in use, the API refuses to start.

- Development API docs (Scalar): <http://localhost:1000/scalar/v1>
- Test API docs (Scalar): <http://localhost:5100/scalar/v1>
- Health check: `/health`

## Configuration

- Business APIs use `/api/v1/...`; legacy `/api/...` paths are rewritten internally by the server for compatibility. See [docs/api-versioning.md](docs/api-versioning.en.md).

API configuration lives in `Blog.Fu.API-main/Blog.Fu.API/appsettings.json`; override it with environment variables in production.

```bat
set JWTToken__Secret=at-least-32-random-characters
set ConnectionStrings__SQLite=Data Source=blog.db;
:: Or SQL Server (legacy spelling SQLSever is also supported)
set UseSQL=SQLServer
set ConnectionStrings__SQLServer=Data Source=...;Initial Catalog=blog;User ID=...;Password=...
set Cors__AllowedOrigins__0=https://your-frontend.example.com
set Security__InitialAdminPassword=at-least-8-character-initial-password
set Swagger__Enabled=false
```

Notes:

- At runtime the API reads `ConnectionStrings:{UseSQL}`, not `ConnectionStrings__Default`; `Default` is only used by the design-time SQLite factory.
- The repository only includes SQLite EF migrations; switching to SQL Server or another provider requires a separate migration assembly, or disabling `Database__AutoCreate` and creating tables beforehand.
- Optional configuration such as email and WeChat Mini Program is documented in `appsettings.json` and [SECURITY.md](Blog.Fu.API-main/SECURITY.en.md).

## Authentication and Sessions

- Access tokens (JWT) are kept only in frontend memory and are never written to localStorage.
- Refresh tokens are stored in the database as SHA256 hashes only and transported via an HttpOnly + SameSite=Lax cookie; expiration, revocation, rotation and replay detection are supported.
- When the access token expires, the frontend automatically calls `account/refreshToken` to renew it and retries once.
- Consecutive login failures are counted and lock the account for 15 minutes after 5 failures; password recovery and registration verification codes each have independent rate limits.
- Logging out calls `account/logout`, and the server revokes the refresh token.

## AI Assistant

In the admin panel, go to "System Management → AI Settings" to configure any model compatible with OpenAI `/chat/completions`:

- Custom endpoint URL, model, API key, temperature, maximum output tokens and system prompt.
- API keys are encrypted with AES-GCM before being stored; the API only returns a masked value. The encryption key comes from `JWTToken__Secret`.
- Public anonymous endpoints are rate-limited by IP; admin endpoints require the "protagonist" role.
- Production only allows public HTTP(S); development / testing can use a local Ollama instance.
- After changing the JWT secret, re-enter the API key.

## Production Deployment

### Docker Compose (Recommended)

```bash
copy deploy\.env.example .env
# Fill in JWT_TOKEN_SECRET and INITIAL_ADMIN_PASSWORD
docker compose up -d --build
```

| Service | Purpose | Entry |
|---|---|---|
| `react` | React blog frontend (non-root nginx) | `/` |
| `angular` | Angular admin panel (non-root nginx) | `/admin/` |
| `api` | .NET API (SignalR / SSE / files) | `/api/`, `/health` |
| `gateway` | nginx reverse proxy | `8088` (default) |

- The database, avatars, gallery, videos, temporary files and logs each use named volumes, so rebuilds do not lose data.
- On first startup, `Database__AutoCreate=true` applies migrations automatically; repeated runs on an existing database are idempotent.
- The API container runs as a non-root user with a `/health` health check; frontend containers also run as non-root with health checks.
- Terminate HTTPS outside the gateway in production and make sure `X-Forwarded-Proto: https` is passed in; the gateway preserves the externally provided protocol header.
- See [docs/operations.md](docs/operations.en.md) for backup / restore, upgrade and rollback.

### Non-Container Deployment

- API: `Blog.Fu.API-main\publish`
- Angular: `blog-fu-angular-main\dist\blog-fu-angular\browser`
- React: `blog-fu-react-master\build`

Serve frontend static files with Nginx / IIS. React uses BrowserRouter, so the static server must fall back unknown paths to `index.html`. See [deploy/nginx/blog.conf](deploy/nginx/blog.conf) for an example.

> Production must use HTTPS. The repository contains no real secrets; the API fails to start when the JWT secret is empty or shorter than 32 bytes.

## Testing and Quality

```bash
# Backend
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

Current thresholds:

| Target | Threshold |
|---|---|
| API | line ≥ 60%, branch ≥ 40% |
| Angular | statements / lines ≥ 45%, branches ≥ 34%, functions ≥ 38% |
| React | statements / lines ≥ 60%, branches ≥ 46%, functions ≥ 50% |
| E2E | Playwright smoke tests for login / articles / i18n / visual checks |
| Performance | Lighthouse resource budgets + performance / accessibility / SEO assertions |

CI has five jobs covering API, Angular, React, Playwright E2E, Docker image build and runtime smoke tests; CodeQL, Dependency Review and Dependabot run independently.

## Known Limitations

- The repository only includes SQLite migrations; SQL Server / MySQL / PostgreSQL / Oracle require their own migration assemblies.
- SQLite suits a single-instance personal blog and does not support concurrent writes from multiple replicas.
- Production HTTPS, DNS, certificates and external monitoring platforms are outside the scope of this repository.
- German / Japanese translations are machine-translated drafts and should be reviewed by native speakers.

## License

This project is licensed under the **GNU General Public License v3.0 (GPL-3.0)**. The `LICENSE` files in the root directory and the three subprojects contain the same GPL-3.0 text.

For the full change history, see [CHANGELOG.md](CHANGELOG.en.md).
