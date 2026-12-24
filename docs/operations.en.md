# Operations Manual

English | [简体中文](operations.md)

## 1. Health Checks

| Endpoint | Purpose |
|---|---|
| `GET /health` | API and database connectivity; 200 when healthy, 503 otherwise |
| `GET /scalar/v1` | API documentation (`Swagger__Enabled=true` required in production) |

In Docker Compose, the API, frontend containers and gateway all have health checks configured; the gateway waits for the API to become healthy before starting.

## 2. Backup and Restore (SQLite)

### Local / Non-Container

1. Stop the API: `scripts\stop.bat`
2. Run: `scripts\backup.bat`
3. Backups are written to `backups\<timestamp>\` and include `blog.db`, `blog.db-wal` and `blog.db-shm`
4. Restore: `scripts\restore.bat backups\<timestamp>`

Restore keeps the current database as `blog.db.before-restore`; make sure the API is stopped before restoring.

### Docker Compose

```bash
# Back up SQLite in the named volume
docker run --rm -v blog-fu_blog-data:/data -v "$PWD/backups:/backup" alpine \
  sh -c 'cp /data/blog.db* /backup/'

# Stop the API before restoring
docker compose stop api
docker run --rm -v blog-fu_blog-data:/data -v "$PWD/backups:/backup" alpine \
  sh -c 'cp /backup/blog.db* /data/'
docker compose start api
```

Recommendations:

- Back up before migrations / upgrades.
- Keep at least the last 7 days plus one monthly copy, with one copy stored off-site.
- Perform a restore drill every quarter; do not just verify that backup files exist.

## 3. Upgrade and Rollback

1. Back up the database.
2. Pull the new code / images, build and start.
3. Monitor `/health`, key endpoints and container logs.
4. On failure, roll back images / code and restore the database from the backup.

Rolling back a single-file SQLite database is simple, but never run migrations concurrently on multiple API replicas.

## 4. Logging

- log4net writes to `Log/GlobalInfoLogs_*.log`, `Log/GlobalExceptionLogs_*.log` and stdout simultaneously.
- In Docker, view stdout with `docker compose logs -f api`.
- Compose configures json-file log rotation (10MB × 3).

## 5. HTTPS and Reverse Proxy

- Production must terminate HTTPS outside the gateway.
- External proxies must pass `X-Forwarded-Proto: https` and `X-Forwarded-For`.
- The gateway preserves externally provided `X-Forwarded-Proto` and does not overwrite it with internal HTTP.
- The API trusts `X-Forwarded-*` only from loopback and RFC1918 private networks.

## 6. Common Issues

| Symptom | Troubleshooting |
|---|---|
| API fails to start with a JWT secret error | Set `JWTToken__Secret` to at least 32 characters |
| API fails to start with a default admin password error | Set `Security__InitialAdminPassword` to at least 8 characters |
| Production login cookie does not work | Check HTTPS and `X-Forwarded-Proto` |
| Data is lost after container rebuild | Check that named volumes and `ConnectionStrings__SQLite=/app/data/blog.db` are used |
| Large file upload fails | Check nginx `client_max_body_size`, API `MaxFileLength` and Tus configuration |
| SQL Server fails to start with a missing migration error | The repository only ships SQLite migrations; generate a migration assembly for that provider |
