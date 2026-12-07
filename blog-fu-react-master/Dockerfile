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

FROM nginx:1.27-alpine AS runtime

COPY deploy/nginx/spa.conf /etc/nginx/conf.d/default.conf
COPY deploy/nginx/security-headers.conf /etc/nginx/snippets/security-headers.conf
COPY --from=build /src/build /usr/share/nginx/html

EXPOSE 80
