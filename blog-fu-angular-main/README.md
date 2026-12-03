# 项目介绍

博客后台管理

# 项目运行

环境要求：Node.js 18+（推荐 20 LTS）、Angular CLI 17（项目自带，无需全局安装）。

```bash
npm install
# 方式一：直连后端
npm start
# 方式二：走代理（会读取 proxy.conf.json）
npm run startProxy
```

接口地址在 `src/environments/environment*.ts` 中配置，默认指向 `http://localhost:1000/api/`。
生产构建请改为 HTTPS 地址，并把后端 `Cors__AllowedOrigins__0` 配成前端域名。

# 博客案例地址

[博客]("http://123.207.251.112:1002/")|
[博客后台管理]("http://123.207.251.112:1001/") |
[博客 API-Swagger 页面]("http://123.207.251.112:1000/swagger")

# 关联 GitHUb 仓库

[react—博客](https://github.com/FuGuangzhi1/blog-fu-react) |
[C#—博客接口](https://github.com/FuGuangzhi1/Blog.Fu.API)

# 博客后台管理技术栈(为什么选择 angular)

1.使用 TypeScrip 编写的项目，拥有更高的可读性<br> 2.模块化分的架构有着更好可扩展性<br>
3.Rxjs 封装的 Http 请求，更好的事件处理机制，不管同步还是异步<br> 4.依赖注入实现的逻辑管理，低耦合、高内聚<br> 5.高 b 格模板，angular 丰富的指令、管道，同时支持自定义<br> 6.响应式开发，良好的用户体验<br>
7.angular 独有的装饰器<br>
