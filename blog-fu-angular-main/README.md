# 项目介绍

博客后台管理

# 项目运行

环境要求：Node.js **24.14+**、Angular **21.2**、ng-zorro-antd **21.3**（CLI 随项目安装，无需全局安装）。

> Angular 22 的 CLI 要求 Node ≥ 24.15.0；当前项目按 Node 24.14 可用的最新版本停留在 Angular 21。

```bash
npm install
# 方式一：直连后端
npm start
# 方式二：走代理（会读取 proxy.conf.json）
npm run startProxy
```

接口地址在 `src/environments/environment*.ts` 中配置：开发环境指向 `http://localhost:1000/api/`，生产环境（`environment.prod.ts`）使用同源 `/api/`，由 Nginx/IIS 把 `/api` 反向代理到 API；如需独立 API 域名，再改为 HTTPS 地址，并把后端 `Cors__AllowedOrigins__0` 配成前端域名。 <!-- 修改人：fgz --> <!-- 修改时间：2026-12-08 10:30 --> <!-- 修改内容：原文要求生产构建改为 HTTPS 地址，实际 environment.prod.ts 已使用同源 /api/，改为同源说明。 -->

# 博客案例地址

演示环境请使用 HTTPS 域名；仓库不再维护明文 HTTP 地址。

# 关联 GitHUb 仓库

[主仓库](https://github.com/FuGuangzhi1/blog) |
[react—博客](https://github.com/FuGuangzhi1/blog-fu-react) |
[C#—博客接口](https://github.com/FuGuangzhi1/Blog.Fu.API)

# 博客后台管理技术栈(为什么选择 angular)

1.使用 TypeScrip 编写的项目，拥有更高的可读性<br> 2.模块化分的架构有着更好可扩展性<br>
3.Rxjs 封装的 Http 请求，更好的事件处理机制，不管同步还是异步<br> 4.依赖注入实现的逻辑管理，低耦合、高内聚<br> 5.高 b 格模板，angular 丰富的指令、管道，同时支持自定义<br> 6.响应式开发，良好的用户体验<br>
7.angular 独有的装饰器<br>

# 功能与体验

## 全局配置

顶栏右侧齿轮按钮打开“全局配置”抽屉，配置保存在 `localStorage.globalConfig`，刷新/重新登录后仍然生效。

- 主题模式：亮色 / 暗色 / 跟随系统
- 主题色：6 个预设 + 自定义取色，实时同步 Ng-Zorro 主色
- 紧凑模式、固定顶栏、侧栏默认折叠
- 显示/隐藏面包屑与页签栏
- 界面语言、表格每页条数、接口请求超时
- 恢复默认、导出 JSON、导入 JSON

## 图片与视频

- 文章封面、个人头像：直接上传、即时预览、可移除，不再手填 URL
- 图库：拖拽/批量上传、下载、删除、全屏预览灯箱（缩放/旋转/切换/缩略图/键盘操作）
- 视频：拖拽/批量上传、搜索、播放信息栏、下载、删除

## 页面视觉

- 统一设计令牌与页面卡片容器
- 侧栏圆角菜单 + 主色高亮，顶栏胶囊语言切换与图标按钮
- 表格、工具栏、表单、按钮、标签、弹窗、抽屉统一圆角、留白与悬停效果
- 暗色模式覆盖自定义业务页面（仪表盘、图库、视频、聊天、权限树等）
- 系统日志页改为筛选卡片 + 条件标签，移除遗留的测试浮层
