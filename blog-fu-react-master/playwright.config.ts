import { defineConfig } from '@playwright/test';

// 新增人：fgz
// 新增时间：2026-12-04 22:05
// 新增内容：跨前端 E2E 配置。默认使用系统 Edge，避免额外下载浏览器；
//           运行前需启动 API(1000)、React(3000)、Angular(4200)。
export default defineConfig({
  timeout: 30_000,
  expect: { timeout: 10_000 },
  reporter: [['list']],
  use: {
    // 本地默认用系统 Edge；CI 安装 Playwright Chromium 后通过环境变量切换。
    channel: process.env.PLAYWRIGHT_CHANNEL || (process.env.CI ? undefined : 'msedge'),
    headless: true,
    ignoreHTTPSErrors: true,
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
  ],
});
