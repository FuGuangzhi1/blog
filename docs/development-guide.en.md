# Business Development Guide (Blog.Fu)

English | [简体中文](development-guide.md)

This document is the reference standard for adding new business modules. Complete runnable examples:

- Backend: `Blog.Fu.API-main/Blog.Fu.API/Controllers/Demo/DemoItemController.cs`
- Backend: `Blog.Fu.API-main/Blog.Fu.API/Services/Demo/DemoItemService.cs`
- DTOs: `Blog.Fu.API-main/Blog.Fu.Entities/DtoModels/Demo/DemoDtos.cs`
- Frontend: `blog-fu-angular-main/src/pages/subpage/demo/`
- Frontend service: `blog-fu-angular-main/src/shared/services/demo.service.ts`

## 1. Directories and Modules

The backend is organized into business-module folders instead of piling all files in the root:

```text
Blog.Fu.API/
├─ Controllers/
│  ├─ Account/      Login, registration, password recovery
│  ├─ Content/      Articles, comments, diaries, authors, search, site, dashboard
│  ├─ Identity/     Users, roles, resources, dictionaries, IP management
│  ├─ Chat/         Chat rooms, private messages, profiles, follow relationships
│  ├─ Media/        Images, videos, file tools
│  ├─ Ai/           AI settings
│  ├─ Tools/        QR codes, ffmpeg, templates, exams and other tool endpoints
│  ├─ Demo/         Feature demo (template for new modules)
│  └─ BaseAutoApiController.cs  Generic CRUD base class
├─ Services/
│  ├─ Account/  Content/  Identity/  Chat/  Media/  Ai/  Tools/  Demo/
│  └─ Infrastructure/  Infrastructure (BaseAutoService, logging, email, refresh tokens)
├─ Utilities/    Authentication, localization, filters, middleware, seed data
└─ wwwroot/language/  Backend localization resources
```

Rules:

- Every new module must create its own `Controllers/<Module>`, `Services/<Module>` and `DtoModels/<Module>` directories.
- One business entity per Service; controllers only adapt HTTP and must not contain SQL or business branches.
- Cross-module calls go through Services, never directly to another module's controller.
- Existing code keeps legacy namespaces for compatibility; new modules should align namespaces with directories, e.g. `Blog.Fu.API.Controllers.Demo`, `Blog.Fu.API.Services.Demo`.

## 2. Backend Layers

### Controller

```csharp
[Controller]
[Route("api/demo/items")]
[Role("主角")]
public sealed class DemoItemController(DemoItemService service) : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> GetList(int page = 1, int size = 10, string? keyword = null)
        => service.GetListAsync(page, size, keyword);

    [HttpPost("upload")]
    [FileSize(5)]
    [FileFormat("png,jpg,jpeg,gif,webp,pdf,txt,md,zip")]
    public Task<IActionResult> Upload(IFormFile file) => service.UploadAsync(file);
}
```

- Explicitly declare `[HttpGet]` / `[HttpPost]` / `[HttpPut]` / `[HttpDelete]` and route templates.
- Use `[Role("主角")]` for permissions (Admin policy); use `[Anonymity]` for public endpoints.
- File uploads must include `[FileSize]` and `[FileFormat]`.
- Never `new` a Service inside a Controller; use constructor injection everywhere.

### Service

- Inject dependencies such as `BlogDBContext` and `IWebHostEnvironment` via the constructor.
- All return values use `Succee` / `Warning` / `Error`; do not throw business exceptions to the frontend.
- Queries use `AsNoTracking()`; writes use `AsTracking()`.
- Pagination: `page = Math.Max(1, page)`, `size = Math.Clamp(size, 1, 50)`, call `CountAsync` first and then `Skip/Take`.
- Soft delete: only set `IsDeleted = true`; queries filter `!x.IsDeleted` by default.
- Creates / updates must set `UpdateTime`; on create, `InitDomainEntity()` / EF interceptors fill audit fields.
- Uploads: validate empty files, size and extension whitelist; generate GUID file names; use only `Path.GetFileName` and never concatenate client paths.

### DTOs and Entities

- Put request / response models under `Blog.Fu.Entities/DtoModels/<Module>`; never expose entities directly to the frontend.
- List DTOs omit large fields (content may be truncated); only detail DTOs return full content.
- Entities inherit `BaseModel` with a non-null `Guid` primary key; the base class provides soft-delete fields.

## 3. Internationalization (Backend)

- Frontends / clients pass `zh-CN`, `en`, `de-DE` or `ja-JP` via the `language` request header; `Accept-Language` is also supported.
- The server normalizes with `LanguageResolver`; missing files / keys fall back to English, then Chinese.
- Static messages should be written to `wwwroot/language/messages/<lang>.json`, with the Chinese original text as the key, for example:

```json
{
  "添加成功": "Added successfully",
  "文章不存在或已删除": "Article does not exist or has been deleted"
}
```

- When adding a language, at least provide: `error/<lang>.json`, `httpCode/<lang>.json`, `utilities/<lang>.json` and `messages/<lang>.json`.
- Prefer unified message constants / resource keys for new business text; if Chinese text is used directly, add the Chinese original to the `messages` dictionary and `MessageLocalizationFilter` translates it automatically.

## 4. Frontend (Angular Admin)

Directory template:

```text
src/pages/subpage/<module>/
├─ <module>.component.ts   # Standalone component importing the NgZorro/Cdk modules it needs
├─ <module>.component.html
└─ <module>.component.scss
src/shared/services/<module>.service.ts
```

- Mount routes under `/home/<module>` and add `AdminGuard` for admin pages; menus are idempotently seeded by `ContentMenuSeeder`. <!-- Modified by: fgz --> <!-- Modified at: 2026-12-08 12:55 --> <!-- Change: Angular has completed the standalone migration; removed the module.ts/routing.ts template and switched to loadComponent. -->
- Routes use `loadComponent: () => import(...)` for lazy loading; no feature `NgModule` is created anymore.
- Services use `@angular/common/http`, return `ResponseResult<T>` and consistently append `{ ...isError }`.
- Tables use `nz-table` with server-side pagination; forms use Reactive Forms; uploads use `FormData`.
- All copy goes through `| t` / `i18n.t()`; do not hardcode Chinese in templates.
- Adding a language: add the `Lang` entry and dictionary in `shared/i18n/i18n.service.ts`; the four language key sets must stay identical, and unit tests verify missing keys. German / Japanese are currently machine-translated drafts; update all four dictionaries together when changing copy. <!-- Modified by: fgz --> <!-- Modified at: 2026-12-08 13:35 --> <!-- Change: All four languages are fully covered with key-coverage tests; added a note to review machine translations. -->

## 5. Testing

Every new module should at least include:

1. Service unit tests: in-memory SQLite + `ServiceTestDb`, covering create, update, delete, pagination and validation.
2. Integration tests: 401 / 403 / 200 for anonymous, regular user and administrator identities.
3. Route contract: add new endpoints to `Blog.Fu.Test/Contract/swagger-baseline.json` and update the operation count.
4. Frontend: component / service unit tests or Playwright smoke tests.

```bash
cd Blog.Fu.API-main && dotnet test
cd blog-fu-angular-main && npm run lint && npm run test:unit && npm run build
```

## 6. Submission Checklist

- [ ] Does the Controller only handle routing / parameters / permissions?
- [ ] Does the Service use DTOs and handle pagination / soft delete / validation?
- [ ] Do uploads restrict size and extension and use GUID file names?
- [ ] Are Chinese / English / German / Japanese copy or fallbacks provided?
- [ ] Are Service tests, integration tests and route contracts added?
- [ ] Are README / architecture docs / menu seeds updated?
- [ ] Are `dotnet test` and Angular / React lint + test + build all green?
