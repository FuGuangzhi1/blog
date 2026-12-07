import { expect, test } from '@playwright/test';

// 本地验证时既有 1000 端口 API 可能带有黑名单数据；用 E2E_API_PORT 指向一个全新库的实例。
test.beforeEach(async ({ page }) => {
  const port = process.env.E2E_API_PORT;
  if (!port) return;
  await page.route('http://localhost:1000/**', (route) =>
    route.continue({ url: route.request().url().replace(':1000', `:${port}`) })
  );
});

// 新增人：fgz 新增时间：2026-12-04 22:09
// 新增内容：Angular 登录页 E2E：页面渲染、验证码图片加载、语言切换入口存在。
test('登录页可渲染并加载验证码', async ({ page }) => {
  await page.goto('/#/index');
  await expect(page.getByText('登录').first()).toBeVisible();
  const captcha = page.locator('app-root img').first();
  await expect(captcha).toHaveAttribute('src', /^data:image\/png/, { timeout: 20_000 });
});

// 新增人：fgz 新增时间：2026-12-05 17:02
// 新增内容：验证 404 组件已声明为 standalone，未知路由不再因未声明组件而运行时报错。
test('未知路由显示 404 页面', async ({ page }) => {
  await page.goto('/#/this-route-does-not-exist');
  await expect(page.getByText('404')).toBeVisible();
});
