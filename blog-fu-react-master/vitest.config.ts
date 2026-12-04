import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';

// 新增人：fgz
// 新增时间：2026-12-04 21:50
// 新增内容：React 单测使用 Vitest + jsdom，避开 CRA Jest 27 在 Node 24 下的模块解析问题。
export default defineConfig({
  plugins: [react()],
  test: {
    environment: 'jsdom',
    include: ['src/**/*.test.tsx'],
    globals: false,
  },
});
