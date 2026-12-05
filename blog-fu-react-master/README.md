# 项目介绍
博客前台（React 19 + Vite 8 + Ant Design 6）

- 登录 / 创作中心 / Markdown 写文章
- 文章搜索、分类筛选、分页、独立详情页 `/blog/:id` 与评论
- 主题：浅色 / 深色 / 跟随系统 + 主题色切换（`localStorage` 持久化）
- 布局：顶部 / 侧边 / 混合导航，内容宽度、导航风格、圆角、密度实时配置

# 项目运行
需要 Node 20.19+ 或 22.12+（Vite 8 要求），推荐 Node 24。

```bash
npm install
cp .env.example .env.local   # 按需修改接口地址
npm run dev                  # 开发服务器 http://localhost:3000
npm run build                # 生产构建输出到 build/
npm run preview              # 本地预览生产包
```

接口地址通过环境变量配置，不再写死在代码里：

- `VITE_API_BASE_URL`：API 根地址，默认同源 `/api/`
- `VITE_IMG_BASE_URL`：图片根地址，默认同源 `/`

# 部署说明
前台使用 BrowserRouter，Nginx/IIS 需要把非文件请求回退到 `index.html`，否则刷新 `/blog/:id` 会 404。旧版 `#/blog?articleId=xxx` 链接会自动跳转到新地址。

# 关联 GitHUb 仓库

- 主仓库：<https://github.com/FuGuangzhi1/blog>
- 后台：<https://github.com/FuGuangzhi1/blog-fu-angular>

# 技术栈
React 19 + Vite 8 + Ant Design 6 + TypeScript + RxJS（仅彩蛋页上传使用）
