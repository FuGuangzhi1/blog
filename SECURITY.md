# Security Policy

简体中文 | [English](SECURITY.en.md)

## Supported versions

| Version | Supported |
|---|---|
| `main` | ✅ |
| 最近 tag | ✅ |
| 更早版本 | ❌ |

## 报告安全漏洞

**请不要在公开 Issue 中提交漏洞细节、利用代码、密钥或用户数据。**

请通过 GitHub Security Advisories 私下报告：

<https://github.com/FuGuangzhi1/blog/security/advisories/new>

报告时请尽量包含：

- 受影响的组件（API / Angular / React / Docker / CI）
- 复现步骤与前置条件
- 影响范围（未授权访问、数据泄露、RCE、DoS 等）
- 相关版本 / commit SHA
- 建议的修复方向（可选）

## 响应时间

- 72 小时内确认收到
- 7 天内完成初步定级与复现
- 修复发布后会在 Security Advisory 中致谢（如你愿意）

> 2026-12-10 安全更新：旧提交中曾包含钉钉测试应用凭据，相关废弃集成代码已删除。若该应用曾上线或仍在使用，请立即在钉钉后台轮换 token/AES Key/corpId，并清理旧提交对应的部署环境。

## 安全边界

更细的后端安全说明见 [`Blog.Fu.API-main/SECURITY.md`](Blog.Fu.API-main/SECURITY.md)，包括：

- JWT / 刷新令牌轮换、HttpOnly Cookie
- PBKDF2 密码哈希与旧哈希升级
- 全局 IP 限流、登录/搜索/AI 分接口限流
- Tus 上传文件按用户归属鉴权
- 上传扩展名 + 文件头校验
- 生产环境默认口令阻断、Swagger 关闭、安全响应头

## 不在范围内

- 需要物理接触设备或已控制服务器的攻击
- 依赖组件的 0day（请同时报告给上游）
- 社会工程、钓鱼
- 本地开发环境的默认测试数据/密钥（不得用于生产）
