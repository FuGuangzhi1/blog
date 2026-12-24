# API 版本策略

简体中文 | [English](api-versioning.en.md)

当前 API 已启用 URL 版本化：

- 业务控制器统一挂到 `/api/v1/<module>/<action>`（由 `ApiVersionPrefixConvention` 全局添加）。
- 旧 `/api/<module>/<action>` 由中间件在路由前内部重写到 `/api/v1/...`，保持旧客户端/脚本可用，不会产生 301 影响 POST。
- 健康检查 `/health`、`/health/live`、`/health/ready` 与 `/scalar` 文档不参与版本化。
- OpenAPI 路径以 `/api/v1/...` 为准；`SwaggerContractTests` 基线锁定 343 个 operation（2026-12-24 新增刷题/生活助手/模拟面试/系统状态接口 22 个）。

## 约定

- 新增/修改接口时保持路径与动词稳定；破坏性变更必须同步 Angular、React、Playwright 与 `Blog.Fu.Test/Contract/swagger-baseline.json`。
- 公开接口用 `[Anonymity]`，管理接口用 `[Role("主角")]`；默认策略要求登录。
- 响应统一为 `AJAXResult`（`State`/`Message`/`Data`/`Total`），文件接口除外。
- 需要 v2 时新增 `ApiVersionPrefixConvention` 的版本映射和独立 Swagger 基线；旧 v1 至少保留一个发布周期，并在 CHANGELOG 标注下线时间。

## 前端

- Angular：`src/environments/environment*.ts` 的 `baseURL` 以 `/api/v1/` 结尾。
- React：`VITE_API_BASE_URL` 默认 `/api/v1/`；本地 `.env.local` 与 E2E 同样使用 v1。
- Nginx 仍只代理 `/api/`，v1 是路径的一部分，无需额外配置。
