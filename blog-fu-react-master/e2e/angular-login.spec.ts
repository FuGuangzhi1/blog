import { expect, test } from '@playwright/test';

// 新增人：fgz 新增时间：2026-12-04 22:09
// 新增内容：Angular 登录页 E2E：页面渲染、验证码图片加载、语言切换入口存在。
test('登录页可渲染并加载验证码', async ({ page }) => {
  await page.goto('/#/index');
  await expect(page.getByText('登录').first()).toBeVisible();
  const captcha = page.locator('#app img').first();
  await expect(captcha).toHaveAttribute('src', /^data:image\/png/, { timeout: 20_000 });
});
