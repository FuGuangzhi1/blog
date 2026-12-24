# API Versioning Strategy

English | [简体中文](api-versioning.md)

The API currently uses URL versioning:

- Business controllers are all mounted at `/api/v1/<module>/<action>` (added globally by `ApiVersionPrefixConvention`).
- Legacy `/api/<module>/<action>` paths are internally rewritten to `/api/v1/...` by middleware before routing, keeping old clients and scripts working without a 301 redirect that would break POST requests.
- Health checks `/health`, `/health/live`, `/health/ready` and `/scalar` documentation are not versioned.
- OpenAPI paths use `/api/v1/...`; the `SwaggerContractTests` baseline locks 343 operations (22 new endpoints for study, life assistant, mock interview and system status added on 2026-12-24).

## Conventions

- Keep paths and HTTP verbs stable when adding or modifying endpoints; breaking changes must update Angular, React, Playwright and `Blog.Fu.Test/Contract/swagger-baseline.json` together.
- Public endpoints use `[Anonymity]`, admin endpoints use `[Role("主角")]`; the default policy requires login.
- Responses use `AJAXResult` (`State` / `Message` / `Data` / `Total`) uniformly, except file endpoints.
- When v2 is needed, add a version mapping in `ApiVersionPrefixConvention` and a separate Swagger baseline; keep v1 for at least one release cycle and note the sunset date in CHANGELOG.

## Frontend

- Angular: `baseURL` in `src/environments/environment*.ts` ends with `/api/v1/`.
- React: `VITE_API_BASE_URL` defaults to `/api/v1/`; local `.env.local` and E2E also use v1.
- Nginx still proxies only `/api/`; v1 is part of the path and needs no extra configuration.
