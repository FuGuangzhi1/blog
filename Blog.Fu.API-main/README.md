# 项目介绍

博客API

# 项目运行

环境要求：.NET 10 SDK（或更高版本，项目已开启 `RollForward=LatestMajor`）。

```bash
# 开发环境：默认使用 SQLite（blog.db），无需额外配置
dotnet run --project Blog.Fu.API

# 运行测试
dotnet test Blog.Fu.Test/Blog.Fu.Test.csproj
```

默认管理员账号：`1314520`。开发/测试环境的种子密码仅用于本地调试，请勿在生产沿用。

生产环境必须设置 `Security__InitialAdminPassword`（至少 8 位）；若数据库仍使用种子密码且未配置该变量，API 会拒绝启动。其余密钥请阅读 [SECURITY.md](SECURITY.md)，通过环境变量配置 JWT 密钥、数据库连接、邮箱等敏感配置。
认证已迁移到 ASP.NET Core 标准 AuthenticationHandler + FallbackPolicy，不再提供 `TheKey` / `Security__BossKey` 等万能通道；管理员维护操作请使用真实“主角”账号登录。

# 博客案例地址

- 项目源码：<https://github.com/FuGuangzhi1/blog>
- 部署后请使用 HTTPS 域名访问，仓库不再维护明文 HTTP 演示地址。

本地接口文档使用 Scalar（由 Swashbuckle 生成 OpenAPI）：<http://localhost:1000/scalar/v1>，旧 `/swagger` 地址会 302 跳转。

# 关联GitHUb仓库

<a href="https://github.com/FuGuangzhi1/blog-fu-react" />react—博客<a/> | <a href="https://github.com/FuGuangzhi1/blog-fu-angular">angular—博客后台<a/>

# 技术栈详细介绍

1. [EFCore完美使用](#jump1)
1. [数据库字典表](#jump2)
1. [Webapi过滤器](#jump2)
1. [Webapi中间件](#jump2)
1. [身份认证](#jump3)
1. [Log4日志记录](#jump4)
1. [代码生成器](#jump4)
1. [动态API](#jump4)
1. [定时任务（RX.Net）](#jump4)
1. [集成TusDotNet](#jump4)
1. [JSON配置](#jump4)
1. [Furl和RestSharp集成](#jump4)
1. [Ffmpeg集成](#jump4)
1. [Execl集成](#jump4)
1. [邮箱集成](#jump4)
1. [二维码集成](#jump4)
1. [验证码集成](#jump4)
1. [Redis集成](#jump4)
1. [Rabbitmq集成](#jump4)
1. [SignalR集成](#jump4)
1. [Docker集成](#jump4)

### <span id="jump1">EFCore</span>

----

### <span id="jump2">Webapi过滤器</span>

----

### <span id="jump3">身份认证</span>

----

# 代码命名规范

1.本项目使用的动态api，服务以Service结尾，接口以Interface结尾<br/>
2.异步方法以Async结尾<br/>
3.字段放在最上面，其次构造，方法<br/>
4.字段顺序 由低到高，属性顺序，由低到高，方法由高到低<br/>
5.本类使用的方法为私有的静态方法<br/>
6.参数超过六个使用结构体，记录或者类<br/>
7.文件夹为命名空间的名字<br/>
8.请使用this和base关键字调用成员<br/>
9.最好不要使用泛型语法糖也可以偷懒<br/>
10.方法，类，记录，结构体，大写开头驼峰命名，变量使用小写开头驼峰命名<br/>
11.私有变量请使用下跨线开头，能readonly就使用readonly<br/>
12.返回前端请使用封装好的实体且数据为对象<br/>
13.请显示释放可释放对象或使用using语法糖<br/>
14.命名请不要简写，lambad表达式参数为第一个字母<br/>
15.特性使用Attribute结尾<br/>
16.公共代码请写注释<br/>
