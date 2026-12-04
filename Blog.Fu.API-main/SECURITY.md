# 安全说明

本文件记录 2026-12-03 的安全整改内容，以及部署前**必须由你手动完成**的密钥轮换。

## 一、上线前必须做的密钥轮换

仓库历史里曾经提交过以下真实凭据，仅从代码中删除**不等于**失效，必须到对应平台重新生成：

| 凭据 | 位置 | 处理方式 |
|---|---|---|
| JWT Secret | 原 `appsettings.json` | 生成 32 字节以上随机值，配置到环境变量 `JWTToken__Secret` |
| SQL Server `sa` 密码 | 原连接字符串 | 修改数据库密码，配置 `ConnectionStrings__Default` |
| QQ 邮箱 SMTP 授权码 | 原 `Mailbox:Password` | 在 QQ 邮箱后台停用旧授权码并重新生成，配置 `Mailbox__Password` |
| 微信小程序 AppSecret | 原 `HondsomeMiniProgram:secret` | 在微信公众平台重置，配置 `HondsomeMiniProgram__secret` |
| 企业微信机器人 key | 原 `WeChatService.Send` | 在群机器人设置中移除旧 key，配置 `WeChat__WorkRobotKey` |
| 开发者应急密钥（原 `TheKey`） | 原 `appsettings.json` | 已废弃；如仍需要应急通道，配置 `Security__BossKey`（≥32 位随机值），否则留空即关闭 |

如果 `123.207.251.112` 上的实例仍在运行，请先下线或立刻修改上述配置，再重新发布。

## 二、启动配置

非开发环境不再内置任何密钥，应用启动时会校验 JWT 密钥长度（<32 字节直接启动失败）。推荐用环境变量注入：

```bash
export JWTToken__Secret="$(openssl rand -base64 48)"
export ConnectionStrings__Default="Data Source=...;User ID=...;Password=..."
export Mailbox__SendAddress="you@example.com"
export Mailbox__Password="smtp-auth-code"
export HondsomeMiniProgram__appid="..."
export HondsomeMiniProgram__secret="..."
export Swagger__Enabled="false"
export Cors__AllowedOrigins__0="https://your-frontend.example.com"
```

开发环境（`ASPNETCORE_ENVIRONMENT=Development`）默认使用 SQLite（`blog.db`）和仅供本地调试的 JWT 密钥，可以直接 `dotnet run`。

## 三、本次已修复的问题

- 删除 `AccessToken: fgz` 万能后门，`Boss` 只接受环境变量中的 ≥32 位密钥，并使用固定时间比较。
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
- 实体没有导航属性与显式索引，关联查询需要手写 Join。
- 读写分离的危险实现已移除；如需读写分离，建议使用独立只读 DbContext，而不是在命令拦截器里切换连接。
- SignalR 使用 Header 鉴权，浏览器 WebSocket 无法携带，实际不可用。
- 前端访问令牌已改为内存存储、刷新令牌使用 HttpOnly Cookie 并支持撤销/轮换；生产仍需 HTTPS。
