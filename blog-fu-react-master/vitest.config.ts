import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';

// 新增人：fgz
// 新增时间：2026-12-04 21:50
// 新增内容：React 单测使用 Vitest + jsdom，避开 CRA Jest 27 在 Node 24 下的模块解析问题。
export default defineConfig({
  plugins: [react()],
  test: {
    environment: 'jsdom',
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：同时匹配 .test.ts 与 .test.tsx，服务层纯逻辑测试不再被漏跑。
    include: ['src/**/*.test.{ts,tsx}'],
    // 修改人：fgz
    // 修改时间：2026-12-04 17:55
    // 修改内容：统一挂载 jsdom polyfill（matchMedia/ResizeObserver），antd 组件测试可正常渲染。
    setupFiles: ['./src/test/setup.ts'],
    globals: false,
    // 新增人：fgz
    // 新增时间：2026-12-08 14:10
    // 修改人：fgz
    // 修改时间：2026-12-10 22:40
    // 修改内容：门槛按加入全部源码后的实测基线设置（当前 lines 63%+、branches 48%+、functions 54%+）。
    coverage: {
      provider: 'v8',
      reporter: ['text-summary', 'lcov'],
      reportsDirectory: './coverage',
      // 修改人：fgz
      // 修改时间：2026-12-10 18:35
      // 修改内容：覆盖率统计包含所有源码文件，排除测试/setup/类型声明，避免只统计被加载文件。
      include: ['src/**/*.{ts,tsx}'],
      exclude: ['src/**/*.test.{ts,tsx}', 'src/test/**', 'src/vite-env.d.ts', 'src/**/*.d.ts'],
      thresholds: {
        statements: 60,
        branches: 46,
        functions: 50,
        lines: 60,
      },
    },
  },
});
