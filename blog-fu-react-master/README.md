# 项目介绍
博客前台（React 19 + Ant Design 6）

- 登录 / 创作中心 / Markdown 写文章
- 文章搜索、分类筛选、分页、详情与评论
- 主题：浅色 / 深色 / 跟随系统 + 主题色切换（`localStorage` 持久化）
- 布局：顶部 / 侧边 / 混合导航，内容宽度、导航风格、圆角、密度实时配置

# 项目运行
需要 Node 18+。

```bash
npm install
cp .env.example .env.local   # 按需修改接口地址
npm start
```

接口地址通过环境变量配置，不再写死在代码里：

- `REACT_APP_API_BASE_URL`：API 根地址，默认 `http://123.207.251.112:1000/api/`
- `REACT_APP_IMG_BASE_URL`：图片根地址，默认 `http://123.207.251.112:1111/`

# 博客案例地址
<a href="http://101.33.199.195:8087">博客<a/> | <a href="http://101.33.199.195:8089">博客后台管理<a/> | <a href="http://101.33.199.195:8088/swagger">博客API-Swagger页面<a/>
# 关联GitHUb仓库

 <a href="https://github.com/FuGuangzhi1/blog-fu-angular">angular—博客后台<a/> | <a href="https://github.com/FuGuangzhi1/Blog.Fu.API">C#—博客接口<a/>
# 博客后台管理技术栈
主要技术栈 react + antd + rxjs
