import { expect, test } from '@playwright/test';
import { rewriteLocalPort } from './rewriteLocalPort';

// 本地验证时既有 1000 端口 API 可能带有黑名单数据；用 E2E_API_PORT 指向一个全新库的实例。
test.beforeEach(async ({ page }) => {
  const port = process.env.E2E_API_PORT;
  if (!port) return;
  // 修改人：fgz
  // 修改时间：2026-12-22 09:40
  // 修改内容：端口重写收敛到仅处理 localhost 的辅助函数。
  await page.route('http://localhost:1000/**', (route) => {
    const incoming = route.request().url();
    return route.continue({ url: rewriteLocalPort(incoming, '1000', port) });
  });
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

// 新增人：fgz
// 新增时间：2026-12-08 13:50
// 新增内容：验证登录页四语言切换真实生效，覆盖 standalone 迁移后的 i18n 运行时。
test('登录页可切换中/英/德/日四语言', async ({ page }) => {
  await page.goto('/#/index');

  await page.getByRole('button', { name: 'DE', exact: true }).click();
  await expect(page.getByText('Inspiration,', { exact: false })).toBeVisible();

  await page.getByRole('button', { name: '日本語', exact: true }).click();
  await expect(page.getByText('ひらめきを、', { exact: false })).toBeVisible();

  await page.getByRole('button', { name: 'EN', exact: true }).click();
  await expect(page.getByText('Gather inspiration,', { exact: false })).toBeVisible();

  await page.getByRole('button', { name: '中文', exact: true }).click();
  await expect(page.getByText('把灵感，', { exact: false })).toBeVisible();
});
