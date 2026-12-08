# 新增人：fgz
# 新增时间：2026-12-05 17:51
# 新增内容：API 多阶段镜像。构建上下文为仓库根目录，先还原再发布，运行阶段只保留产物。
#           数据库与上传目录使用命名卷，容器重建不丢数据。

# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 根目录的 Directory.Build.props 统一了目标框架与语言版本，必须一起复制
COPY Directory.Build.props ./
COPY Blog.Fu.API-main/ ./Blog.Fu.API-main/

RUN dotnet restore Blog.Fu.API-main/Blog.Fu.sln
RUN dotnet publish Blog.Fu.API-main/Blog.Fu.API/Blog.Fu.API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

# 健康检查需要 curl；MP4→GIF 依赖 ffmpeg；PDF/Word 导出中文需要 CJK 字体
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl ffmpeg fonts-noto-cjk \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app/publish ./

# 数据库、头像、图库、视频、临时文件目录统一创建并交给非 root 用户
RUN mkdir -p /app/data \
        /app/App_Data/tusfiles \
        /app/wwwroot/avatar \
        /app/wwwroot/picture \
        /app/wwwroot/video \
        /app/wwwroot/file \
    && chown -R app:app /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    TZ=Asia/Shanghai

USER app
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=40s --retries=5 \
    CMD curl -fsS http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Blog.Fu.API.dll"]
