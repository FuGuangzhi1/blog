import { expect, test } from '@playwright/test';

// 新增人：fgz 新增时间：2026-12-04 22:08
// 新增内容：React 博客前台 E2E：导航渲染 + 文章列表加载。
test('博客前台能加载文章列表', async ({ page }) => {
  await page.goto('/#/blog');
  await expect(page.getByRole('link', { name: /首页|Home/ }).first()).toBeVisible();
  await expect(page.locator('.blog-card').first()).toBeVisible({ timeout: 20_000 });
});
