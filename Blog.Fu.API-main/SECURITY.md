# 安全说明

简体中文 | [English](SECURITY.en.md)

本文件记录 2026-12-03 的安全整改内容，以及部署前**必须由你手动完成**的密钥轮换。

> 2026-12-10 安全更新：旧提交中曾包含钉钉测试应用凭据，相关废弃集成代码已删除。若该应用曾上线或仍在使用，请立即在钉钉后台轮换 token/AES Key/corpId，并清理旧提交对应的部署环境。

## 一、上线前必须做的密钥轮换

仓库历史里曾经提交过以下真实凭据，仅从代码中删除**不等于**失效，必须到对应平台重新生成：

| 凭据 | 位置 | 处理方式 |
|---|---|---|
| JWT Secret | 原 `appsettings.json` | 生成 32 字节以上随机值，配置到环境变量 `JWTToken__Secret` |
| SQL Server `sa` 密码 | 原连接字符串 | 修改数据库密码，配置 `ConnectionStrings__SQLServer` |
| QQ 邮箱 SMTP 授权码 | 原 `Mailbox:Password` | 在 QQ 邮箱后台停用旧授权码并重新生成，配置 `Mailbox__Password` |
| 微信小程序 AppSecret | 原 `HandsomeMiniProgram:secret` | 在微信公众平台重置，配置 `HandsomeMiniProgram__secret` |
| 企业微信机器人 key | 原 `WeChatService.Send` | 在群机器人设置中移除旧 key，配置 `WeChat__WorkRobotKey` |
| 开发者应急密钥（原 `TheKey` / `Security__BossKey`） | 原 `appsettings.json` | 已彻底移除；标准认证上线后不再提供任何万能 key，管理员操作必须使用真实“主角”账号登录 |

<!-- 修改人：fgz -->
<!-- 修改时间：2026-12-08 10:30 -->
<!-- 修改内容：删除历史公网 IP 地址，改为“原公网部署主机”文字描述，避免仓库继续包含公网 IP。 -->

如果原公网部署主机上的实例仍在运行，请先下线或立刻修改上述配置，再重新发布。

## 二、启动配置

非开发环境不再内置任何密钥，应用启动时会校验 JWT 密钥长度（<32 字节直接启动失败）。推荐用环境变量注入：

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

开发环境（`ASPNETCORE_ENVIRONMENT=Development`）默认使用 SQLite（`blog.db`）和仅供本地调试的 JWT 密钥，可以直接 `dotnet run`。

## 三、本次已修复的问题

- 删除 `AccessToken: fgz` 万能后门；2026-12-07 又移除了 `Boss` 应急通道，所有请求统一走 ASP.NET Core 标准认证与授权。
- `appsettings.json` / `appsettings.Development.json` 中移除全部真实凭据，改为空值或占位符。
- 删除匿名读取 `appsettings.json` 的 `HighConcurrencyTest` 接口。
- `ShowTimeController` 六个任意 URL 请求接口不再匿名，并新增 SSRF 地址校验（拒绝回环、内网、链路本地、云元数据地址）。
- `FfmpegController` 不再经过 `cmd.exe` 拼命令，改为 `ProcessStartInfo.ArgumentList`；后缀白名单校验。
- 修复 `FileController.ZipToFile`、`AddVideoBase64`、`BuilderController`、`FileDownload` 的路径穿越。
- 密码从无盐 MD5 改为 PBKDF2-SHA256（210,000 次迭代），历史 MD5 登录成功后自动升级。
- 验证码答案不再通过 `codeText` 响应头和日志下发。
- 用户、角色、资源、字典、IP 管理、考试、日记、测试、ffmpeg 等接口补充「主角」角色校验。
- 接口文档（Scalar + OpenAPI）默认仅开发环境开启（`Swagger__Enabled` 可覆盖）；CORS 从 `AllowAnyOrigin` 改为白名单。
- 限流 key 从“全局方法名”改为“IP + 方法”，避免单点刷爆导致全站 429。

## 四、仍未处理（建议后续跟进）

- ~~数据库没有任何 EF 迁移文件~~ 已引入 EF Core 迁移（`Blog.Fu.EFCore/Migrations`），开发/测试启动自动迁移，生产可执行 `scripts\db-migrate.bat`。
- 实体已定义导航属性，`BlogDBContext.ModelCreating.cs` 中配置了外键关系（`HasOne` / `WithMany` / `HasForeignKey`）与显式索引（`HasIndex`），关联查询不再需要全部手写 Join。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 10:30 --> <!-- 修改内容：原“实体没有导航属性与显式索引”已过期，按当前 EF 模型配置改为存在外键关系与显式索引。 -->
- 读写分离的危险实现已移除；如需读写分离，建议使用独立只读 DbContext，而不是在命令拦截器里切换连接。
- SignalR 鉴权已支持 `access_token` 查询参数回退（浏览器 WebSocket 无法携带自定义头）；反向代理需避免把查询字符串写入访问日志。
- 前端访问令牌已改为内存存储、刷新令牌使用 HttpOnly Cookie 并支持撤销/轮换；生产仍需 HTTPS。

## 五、2026-12-05 全面优化

- JWT 开启 Issuer/Audience 校验，启动时强制检查 `JWTToken:Issuer`、`JWTToken:Audience` 非空。
- 生产环境若默认管理员仍使用种子密码且未配置 `Security__InitialAdminPassword`，API 拒绝启动；README 不再公开明文密码。
- SignalR `JoinUserGroup` 只使用 JWT 中的当前用户 ID，禁止加入他人用户组；`AddToGroup`/`SendMessageToGroup` 只接受 `room-{guid}` 组名。
- 全局搜索改为数据库端 UNION ALL 分页，增加 50 字符关键字上限与 IP 限流（20 次/10 秒）。
- 上传表单字段值限制降到 64KB、分段头部限制降到 1MB；`FileSize`/`FileFormat` 过滤器修复为超限即返回，并支持文件数组与大小写扩展名。
- React 前台改用 BrowserRouter，文章详情为 `/blog/:id`；RSS/Sitemap 输出真实文章路径。
- React 构建从 CRA 迁移到 Vite，移除未使用的 markdown 高亮依赖；Angular 后台补充 404 修复、移动端抽屉菜单与管理员路由守卫。

## 六、2026-12-07 认证与边界加固

- 新增 `AccessTokenAuthenticationHandler`，把原 `CustomAuthonizationMiddleware` 的 token 解析迁到 ASP.NET Core 标准认证；保留 `AccessToken` 请求头与 SignalR `access_token` 查询参数兼容。
- 启用 `AddAuthorization` + `FallbackPolicy`，匿名端点通过 `AnonymityAttribute : IAllowAnonymous` 显式放行；启动时不再有任何万能 key。
- 删除 `Boss`、`SystemFilterAttribute`、`DynamicRoleAttribute`：代码生成与 ffmpeg 转换改为 `[Role("主角")]`，建库/删库控制器仅允许 Development/Test。
- 启用 `UseForwardedHeaders`（仅信任 loopback 与 RFC1918 私网），nginx TLS 终止时 `Request.IsHttps` 与刷新 Cookie 的 `Secure` 正确生效；限流/黑名单也能拿到真实客户端 IP。
- API 增加安全响应头（`X-Content-Type-Options`、`X-Frame-Options`、`Referrer-Policy`、`Permissions-Policy`、`Cross-Origin-Resource-Policy`）；nginx 网关、SPA、裸机 TLS 配置同步补齐，HTTPS 入口下发 HSTS。
- 覆盖率门禁：`dotnet test` 使用 coverlet.msbuild，排除 EF 迁移后 line 覆盖率下限 60%、branch 40%；当前后端 163 个测试、Angular 76、React 48；业务接口统一 /api/v1，旧 /api 内部兼容重写。


## 七、2026-12-07 架构重写后的安全边界

- 删除动态 API 与 `Boss` 应急通道；40 个业务服务改为 40 个薄控制器，路由由 `SwaggerContractTests` 锁定（基线 292 个 operation；删除废弃/测试路由后基线已更新）。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 10:30 --> <!-- 修改内容：operation 数按 Contract/swagger-baseline.json 实际值统一为 304（301 paths）。 -->
- 全部 `[Role("主角")]` 改为 ASP.NET Core `Admin` 授权策略；token 的 `role` claim 优先，旧 token 回退数据库查询。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 11:20 --> <!-- 修改内容：角色特性调用点数量会随重构变化，改为“全部”，不再写死 36 处。 -->
- JWT 改为标准 claim，默认不再携带完整 User JSON/PII；`Jwt:LegacyUserClaim` 仅为旧客户端保留回退开关。
- 全局 IP 固定窗口限流：默认 600 次/分钟（`RateLimit:PermitLimit` 可覆盖）；登录/注册 60 次/分钟、搜索 120 次/分钟、前台 AI 对话 20 次/10 分钟，超限 429。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 11:25 --> <!-- 修改内容：按实际实现写清各端点阈值：全局限流 600/min，AI 为 20 次/10 分钟。 -->
- API CSP 为 `default-src 'none'`（Scalar 文档页单独放行）；nginx 增加前端 CSP、HSTS 与基础安全头。
- 账号找回：邮箱验证码 10 分钟有效，密码至少 8 位，重置成功后撤销该用户全部未撤销刷新令牌；发送接口不区分邮箱是否存在，避免账号枚举。
- 删除演示端点 `TestTableService` 与 `ShowTimeController`，减少生产攻击面。
