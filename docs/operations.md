# 运维手册

简体中文 | [English](operations.en.md)

## 1. 健康检查

| 端点 | 用途 |
|---|---|
| `GET /health` | API 与数据库连通性；正常 200，异常 503 |
| `GET /scalar/v1` | 接口文档（生产需 `Swagger__Enabled=true`） |

Docker Compose 中 API、前端容器与网关均配置了健康检查；网关等待 API healthy 后启动。

## 2. 备份与恢复（SQLite）

### 本地/非容器

1. 停止 API：`scripts\stop.bat`
2. 执行：`scripts\backup.bat`
3. 备份输出到 `backups\<时间戳>\`，包含 `blog.db`、`blog.db-wal`、`blog.db-shm`
4. 恢复：`scripts\restore.bat backups\<时间戳>`

恢复会保留当前库为 `blog.db.before-restore`，恢复前请确认 API 已停止。

### Docker Compose

```bash
# 备份命名卷中的 SQLite
docker run --rm -v blog-fu_blog-data:/data -v "$PWD/backups:/backup" alpine \
  sh -c 'cp /data/blog.db* /backup/'

# 恢复前停止 API
docker compose stop api
docker run --rm -v blog-fu_blog-data:/data -v "$PWD/backups:/backup" alpine \
  sh -c 'cp /backup/blog.db* /data/'
docker compose start api
```

建议：

- 迁移/升级前先备份。
- 至少保留最近 7 天与每月 1 份，异地保存一份。
- 每季度做一次恢复演练，不要只验证备份文件存在。

## 3. 升级与回滚

1. 备份数据库。
2. 拉取新代码/镜像，构建并启动。
3. 观察 `/health`、关键接口与容器日志。
4. 失败时回滚镜像/代码，并用备份恢复数据库。

SQLite 单文件数据库回滚简单，但不要在多副本 API 上同时运行迁移。

## 4. 日志

- log4net 同时写 `Log/GlobalInfoLogs_*.log`、`Log/GlobalExceptionLogs_*.log` 和 stdout。
- Docker 使用 `docker compose logs -f api` 查看 stdout。
- Compose 已配置 json-file 日志轮转（10MB × 3）。

## 5. HTTPS 与反向代理

- 生产必须在网关外层终止 HTTPS。
- 外部代理需传递 `X-Forwarded-Proto: https` 与 `X-Forwarded-For`。
- 网关保留外部传入的 `X-Forwarded-Proto`，不会覆盖成内部 HTTP。
- API 只信任 loopback 与 RFC1918 私网的 `X-Forwarded-*`。

## 6. 常见故障

| 现象 | 排查 |
|---|---|
| API 启动失败，提示 JWT 密钥 | 设置 `JWTToken__Secret` 至少 32 位 |
| API 启动失败，提示默认管理员密码 | 设置 `Security__InitialAdminPassword` 至少 8 位 |
| 生产登录 Cookie 不生效 | 检查 HTTPS 与 `X-Forwarded-Proto` |
| 容器重建后数据丢失 | 检查是否使用命名卷与 `ConnectionStrings__SQLite=/app/data/blog.db` |
| 上传大文件失败 | 检查 nginx `client_max_body_size`、API `MaxFileLength`、Tus 配置 |
| SQL Server 启动报缺少迁移 | 仓库只内置 SQLite 迁移，需为该 Provider 生成迁移程序集 |
