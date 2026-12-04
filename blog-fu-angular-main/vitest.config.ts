import { defineConfig } from 'vitest/config';

// 新增人：fgz
// 新增时间：2026-12-04 20:45
// 新增内容：Angular 纯逻辑单测配置（Vitest + jsdom），不依赖 Karma/浏览器。
export default defineConfig({
  test: {
    environment: 'jsdom',
    include: ['src/**/*.spec.ts'],
    globals: false,
  },
});
