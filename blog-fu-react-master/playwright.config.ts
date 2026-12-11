import { defineConfig } from '@playwright/test';

// 新增人：fgz
// 新增时间：2026-12-04 22:05
// 新增内容：跨前端 E2E 配置。默认使用系统 Edge，避免额外下载浏览器；
//           运行前需启动 API(1000)、React(3000)、Angular(4200)。
export default defineConfig({
  timeout: 30_000,
  expect: { timeout: 10_000 },
  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：增加 HTML 报告，CI 失败重试 1 次，保证上传的 playwright-report 真实存在。
  reporter: [['list'], ['html', { open: 'never' }]],
  retries: process.env.CI ? 1 : 0,
  // 修改人：fgz
  // 修改时间：2026-12-08 14:10
  // 修改内容：CI 单 worker 串行，避免多个项目同时访问 dev server 时的偶发语言/截图竞态。
  workers: process.env.CI ? 1 : undefined,
  use: {
    // 本地默认用系统 Edge；CI 安装 Playwright Chromium 后通过环境变量切换。
    channel: process.env.PLAYWRIGHT_CHANNEL || (process.env.CI ? undefined : 'msedge'),
    headless: true,
    ignoreHTTPSErrors: true,
    // 修改人：fgz
    // 修改时间：2026-12-08 10:30
    // 修改内容：首次重试才记录 trace，截图只在失败时保留，减少 CI 产物体积。
    trace: 'on-first-retry',
    screenshot: 'only-on-failure',
  },
  projects: [
    {
      name: 'react-blog',
      testMatch: /(react-blog|visual)\.spec\.ts/,
      use: { baseURL: 'http://localhost:3000' },
    },
    {
      name: 'angular-admin',
      testMatch: /angular-login\.spec\.ts/,
      use: { baseURL: 'http://localhost:4200' },
    },
    {
      // 新增人：fgz 新增时间：2026-12-10 22:22 新增内容：axe 无障碍扫描单独项目。
      name: 'accessibility',
      testMatch: /accessibility\.spec\.ts/,
      use: { baseURL: 'http://localhost:3000' },
    },
  ],
});
