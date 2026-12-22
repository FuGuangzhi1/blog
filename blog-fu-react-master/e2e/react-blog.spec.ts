import { expect, test } from '@playwright/test';
import { rewriteLocalPort } from './rewriteLocalPort';

// 新增人：fgz 新增时间：2026-12-04 22:08
// 新增内容：React 博客前台 E2E：导航渲染 + 文章列表加载。
// 修改人：fgz 修改时间：2026-12-05 16:52
// 修改内容：HashRouter 迁移到 BrowserRouter，E2E 地址改为 /blog，并补充文章独立详情页断言。
// 修改人：fgz
// 修改时间：2026-12-08 14:00
// 修改内容：支持 E2E_API_PORT 把同源 /api 请求转发到全新 API 实例，避免本地旧库黑名单/空数据影响用例。
test.beforeEach(async ({ page }) => {
  const port = process.env.E2E_API_PORT;
  if (!port) return;
  // 修改人：fgz
  // 修改时间：2026-12-22 09:40
  // 修改内容：端口重写收敛到仅处理 localhost 的辅助函数，并显式校验目标主机与端口。
  // 本地 .env.local 把 API 指到 1000；生产/默认配置走同源 /api/。两种都覆盖。
  await page.route('http://localhost:1000/**', (route) => {
    const incoming = route.request().url();
    return route.continue({ url: rewriteLocalPort(incoming, '1000', port) });
  });
  await page.route('http://localhost:3000/api/**', (route) => {
    const incoming = route.request().url();
    return route.continue({ url: rewriteLocalPort(incoming, '3000', port) });
  });
});

test('博客前台能加载文章列表', async ({ page }) => {
  await page.goto('/blog');
  await expect(page.getByRole('link', { name: /首页|Home/ }).first()).toBeVisible();
  await expect(page.locator('.blog-card').first()).toBeVisible({ timeout: 20_000 });
});

test('文章详情使用独立 URL', async ({ page }) => {
  await page.goto('/blog');
  const firstCard = page.locator('.blog-card').first();
  await expect(firstCard).toBeVisible({ timeout: 20_000 });
  await firstCard.click();

  await expect(page).toHaveURL(/\/blog\/[0-9a-f-]{36}/);
  await expect(page.locator('.detail-title').first()).toBeVisible({ timeout: 20_000 });
});

// 新增人：fgz
// 新增时间：2026-12-08 13:50
// 新增内容：验证前台德语/日语词典与 localStorage 切换真实生效。
test('前台支持德语/日语界面', async ({ page }) => {
  await page.goto('/blog');
  await page.evaluate(() => window.localStorage.setItem('lang', 'de'));
  await page.reload();
  await expect(page.getByRole('link', { name: 'Startseite' }).first()).toBeVisible();

  await page.evaluate(() => window.localStorage.setItem('lang', 'ja'));
  await page.reload();
  await expect(page.getByRole('link', { name: 'ホーム' }).first()).toBeVisible();
});
