import { expect, test } from '@playwright/test';

// 新增人：fgz 新增时间：2026-12-04 22:08
// 新增内容：React 博客前台 E2E：导航渲染 + 文章列表加载。
// 修改人：fgz 修改时间：2026-12-05 16:52
// 修改内容：HashRouter 迁移到 BrowserRouter，E2E 地址改为 /blog，并补充文章独立详情页断言。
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
