import { expect, test } from '@playwright/test';

// 新增人：fgz
// 新增时间：2026-12-07 19:55
// 新增内容：响应式视觉冒烟：桌面/移动端首页不能出现横向溢出，并保存截图作为验收产物。
test('首页桌面与移动端布局无横向溢出', async ({ page }, testInfo) => {
  for (const viewport of [
    { width: 1440, height: 900 },
    { width: 390, height: 844 },
  ]) {
    await page.setViewportSize(viewport);
    await page.goto('/main');
    await expect(page.locator('footer, #foot').first()).toBeVisible({ timeout: 20_000 });

    const hasHorizontalOverflow = await page.evaluate(
      () => document.documentElement.scrollWidth > document.documentElement.clientWidth + 1
    );
    expect(hasHorizontalOverflow).toBe(false);

    await testInfo.attach(`home-${viewport.width}.png`, {
      body: await page.screenshot({ fullPage: true }),
      contentType: 'image/png',
    });
  }
});
