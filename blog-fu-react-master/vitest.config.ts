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
  },
});
