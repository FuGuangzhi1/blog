# API 版本策略

当前 API 路由统一为 `/api/<module>/<action>`，未做 URL 版本前缀。个人博客只有一套前端随仓库发布，升级时前后端同版本部署即可。

## 约定

- 新增/修改接口时保持路径与动词稳定；破坏性变更必须同步 Angular、React、Playwright 与 `Blog.Fu.Test/Contract/swagger-baseline.json`。
- `SwaggerContractTests` 锁定 operation 数量与路径；删改接口必须显式更新基线并在 PR 说明。
- 公开接口用 `[Anonymity]`，管理接口用 `[Role("主角")]`；默认策略要求登录。
- 响应统一为 `AJAXResult`（`State`/`Message`/`Data`/`Total`），文件接口除外。

## 未来引入 `/api/v1`

如果出现第三方客户端或多版本并存需求：

1. 通过 `IApplicationModelConvention` 给业务控制器统一加 `v1` 前缀。
2. 用重写中间件把旧 `/api/*` 映射到 `/api/v1/*`，标记为 deprecated。
3. 为每个版本维护独立 Swagger 基线与契约测试。
4. 至少保留一个发布周期的旧前缀，并在 CHANGELOG 中写明下线时间。

在此之前，不引入版本前缀，避免 300+ operation 的基线一次性翻倍。
