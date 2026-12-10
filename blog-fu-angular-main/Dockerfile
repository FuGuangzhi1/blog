# 新增人：fgz
# 新增时间：2026-12-05 17:51
# 新增内容：Angular 后台多阶段镜像。构建时写入 /admin/ 基路径，
#           由网关把 /admin/ 反向代理到本容器；静态资源交给 nginx 托管。

# syntax=docker/dockerfile:1
FROM node:24-alpine AS build
WORKDIR /src

COPY blog-fu-angular-main/package.json blog-fu-angular-main/package-lock.json ./
RUN npm ci

COPY blog-fu-angular-main/ ./

# 通过构建参数适配“挂在 /admin/ 子路径”或“独立域名根路径”
ARG BASE_HREF=/admin/
RUN npm run build -- --configuration production --base-href "${BASE_HREF}"

# 修改人：fgz 修改时间：2026-12-10 21:50 修改内容：前端容器改用非 root nginx 镜像，监听 8080。
FROM nginxinc/nginx-unprivileged:1.27-alpine AS runtime

COPY deploy/nginx/spa.conf /etc/nginx/conf.d/default.conf
COPY deploy/nginx/security-headers.conf /etc/nginx/snippets/security-headers.conf
COPY --from=build /src/dist/blog-fu-angular/browser /usr/share/nginx/html

EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \n    CMD wget -q -O /dev/null http://127.0.0.1:8080/ || exit 1
