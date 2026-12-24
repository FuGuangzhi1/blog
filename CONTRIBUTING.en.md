# Contributing Guide

English | [简体中文](CONTRIBUTING.md)

Issues and Pull Requests are welcome. This repository is a personal full-stack blog, but it follows a formal project workflow: small commits, green CI and synchronized documentation.

## 1. Local Setup

```bash
git clone https://github.com/FuGuangzhi1/blog.git
cd blog
```

See the [README](README.en.md) for requirements, startup scripts and account details.

## 2. Branch Naming

Create branches from the latest `main`; do not pile changes directly onto `main`:

```bash
git switch main
git pull --ff-only
git switch -c feat/my-feature
```

Recommended prefixes:

- `feat/` new feature
- `fix/` bug fix
- `refactor/` refactoring
- `docs/` documentation
- `chore/` tooling / dependencies
- `ci/` pipelines

## 3. Commit Messages

Use Conventional Commits style, in English and imperative mood:

```text
feat: add article bookmark api
fix: handle expired refresh token
docs: update docker deployment guide
chore: bump dependencies
```

One commit should do one thing; do not mix formatting, refactoring and features together.

## 4. Local Verification

Before committing, at least run the checks for the affected side:

```bash
# Backend
cd Blog.Fu.API-main
dotnet build Blog.Fu.sln --configuration Release
dotnet test Blog.Fu.Test/Blog.Fu.Test.csproj --configuration Release `
  -p:CollectCoverage=true -p:CoverletOutputFormat=cobertura `
  -p:Threshold=60%2C40 -p:ThresholdType=line%2Cbranch -p:ThresholdStat=total `
  -p:ExcludeByFile="**/Migrations/*.cs"

# Angular admin panel
cd blog-fu-angular-main
npm run lint
npm run test:coverage
npm run build

# React frontend
cd blog-fu-react-master
npm run typecheck
npm run lint
npm run test:coverage
npm run build
```

For UI changes, add or update Playwright cases; for API or database migration changes, make sure the Swagger contract tests pass.

## 5. Creating a Pull Request

1. Push the branch:
   ```bash
   git push -u origin feat/my-feature
   ```
2. Open the repository page; GitHub will show **Compare & pull request** — click it.
3. Set `base` to `main` and `compare` to your branch.
4. Fill in the PR template: what changed, why, and how it was verified.
5. Wait for all five CI jobs to pass:
   - API (.NET 10)
   - Angular Admin
   - React Blog
   - Docker Images
   - Playwright E2E
6. Click **Squash and merge** (recommended to keep `main` history clean).
7. After merging, click **Delete branch** to remove the remote branch.

> If CI fails: open the failed job logs, fix the issue and keep committing + pushing to the same branch; the PR updates automatically.

## 6. Rules for Changing `main` Directly

- Force pushes and deletion are forbidden on `main`.
- Day-to-day changes should still go through PRs; urgent fixes can be pushed directly, but CI must be confirmed green.
- Never commit secrets, tokens, database files, logs, `node_modules`, `bin/obj`.

## 7. Code Conventions

- Add "modifier / time / content" comments for new or modified code according to project conventions.
- Frontend copy must be synchronized across the `zh/en/de/ja` dictionaries; unit tests verify key sets.
- New APIs use thin controllers under `Controllers/` + business services under `Services/`; update the Swagger contract baseline.
- Databases change only through EF Core migrations; never edit production databases by hand.
- Do not introduce dependencies with unclear commercial licensing; prefer MIT / Apache-2.0 / BSD.

## 8. Release

Maintainers can trigger the Release workflow by tagging:

```bash
git tag v1.0.0
git push origin v1.0.0
```

The workflow builds API / Angular / React, packages `Blog.Fu-v1.0.0.zip` and creates a GitHub Release.

## 9. Security Issues

Do not report vulnerability details publicly; report privately according to [SECURITY.en.md](SECURITY.en.md).
