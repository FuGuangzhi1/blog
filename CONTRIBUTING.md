# 贡献指南

简体中文 | [English](CONTRIBUTING.en.md)

欢迎提交 Issue 和 Pull Request。这个仓库是个人全栈博客，但流程按正式项目来：小步提交、CI 必须绿、文档同步。

## 1. 本地准备

```bash
git clone https://github.com/FuGuangzhi1/blog.git
cd blog
```

环境要求、启动脚本和账号说明见 [README](README.md)。

## 2. 分支命名

从最新 `main` 拉分支，不要直接在 `main` 上堆改动：

```bash
git switch main
git pull --ff-only
git switch -c feat/my-feature
```

推荐前缀：

- `feat/` 新功能
- `fix/` 修复
- `refactor/` 重构
- `docs/` 文档
- `chore/` 工程化 / 依赖
- `ci/` 流水线

## 3. 提交信息

使用 Conventional Commits 风格，英文、祈使句：

```text
feat: add article bookmark api
fix: handle expired refresh token
docs: update docker deployment guide
chore: bump dependencies
```

一个提交只做一件事；不要把格式化、重构、功能混在一起。

## 4. 本地验证

提交前至少跑对应端的检查：

```bash
# 后端
cd Blog.Fu.API-main
dotnet build Blog.Fu.sln --configuration Release
dotnet test Blog.Fu.Test/Blog.Fu.Test.csproj --configuration Release `
  -p:CollectCoverage=true -p:CoverletOutputFormat=cobertura `
  -p:Threshold=60%2C40 -p:ThresholdType=line%2Cbranch -p:ThresholdStat=total `
  -p:ExcludeByFile="**/Migrations/*.cs"

# Angular 后台
cd blog-fu-angular-main
npm run lint
npm run test:coverage
npm run build

# React 前台
cd blog-fu-react-master
npm run typecheck
npm run lint
npm run test:coverage
npm run build
```

涉及 UI 的改动请补充/更新 Playwright 用例；涉及接口或数据库迁移的改动必须确认 Swagger 契约测试通过。

## 5. 创建 Pull Request

1. 推送分支：
   ```bash
   git push -u origin feat/my-feature
   ```
2. 打开仓库页面，GitHub 会提示 **Compare & pull request**，点击进入。
3. `base` 选 `main`，`compare` 选你的分支。
4. 按 PR 模板填写：改了什么、为什么、怎么验证。
5. 等 CI 五个 job 全绿：
   - API (.NET 10)
   - Angular Admin
   - React Blog
   - Docker Images
   - Playwright E2E
6. 点 **Squash and merge**（推荐，保持 main 历史干净）。
7. 合并后点 **Delete branch** 删除远程分支。

> 如果 CI 红了：点进失败的 job 看日志，修复后在同一分支继续 commit + push，PR 会自动更新。

## 6. 直接改 main 的规则

- `main` 禁止强制推送和删除。
- 日常改动仍建议走 PR；紧急修复可以直接推送，但必须确认 CI 全绿。
- 不要提交密钥、token、数据库文件、日志、`node_modules`、`bin/obj`。

## 7. 代码规范

- 新增/修改代码按项目约定加“修改人/时间/内容”注释。
- 前端文案必须同步 `zh/en/de/ja` 四份词典；键集合由单测校验。
- 新增 API 走 `Controllers/` 薄控制器 + `Services/` 业务服务；同步更新 Swagger 契约基线。
- 数据库只使用 EF Core 迁移，不手改生产库。
- 不引入商业授权不明确的依赖；优先 MIT/Apache-2.0/BSD。

## 8. 发布

维护者打 tag 即可触发 Release 工作流：

```bash
git tag v1.0.0
git push origin v1.0.0
```

工作流会构建 API / Angular / React，打包 `Blog.Fu-v1.0.0.zip` 并创建 GitHub Release。

## 9. 安全问题

不要公开提交漏洞细节，按 [SECURITY.md](SECURITY.md) 私下报告。
