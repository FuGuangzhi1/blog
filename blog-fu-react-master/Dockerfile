# 新增人：fgz
# 新增时间：2026-12-05 17:51
# 新增内容：React 博客前台多阶段镜像。Vite 构建产物输出到 build/，
#           运行阶段用 nginx 托管并对 BrowserRouter 做 SPA fallback。

# syntax=docker/dockerfile:1
FROM node:24-alpine AS build
WORKDIR /src

COPY blog-fu-react-master/package.json blog-fu-react-master/package-lock.json ./
RUN npm ci

COPY blog-fu-react-master/ ./
RUN npm run build

# 修改人：fgz 修改时间：2026-12-10 21:50 修改内容：前端容器改用非 root nginx 镜像，监听 8080。
FROM nginxinc/nginx-unprivileged:1.27-alpine AS runtime

COPY deploy/nginx/spa.conf /etc/nginx/conf.d/default.conf
COPY deploy/nginx/security-headers.conf /etc/nginx/snippets/security-headers.conf
COPY --from=build /src/build /usr/share/nginx/html

EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \n    CMD wget -q -O /dev/null http://127.0.0.1:8080/ || exit 1
