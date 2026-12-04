import { fileURLToPath } from 'node:url';
import { defineConfig } from 'vitest/config';

// 新增人：fgz
// 新增时间：2026-12-04 20:45
// 新增内容：Angular 纯逻辑单测配置（Vitest + jsdom），不依赖 Karma/浏览器。
// 修改人：fgz
// 修改时间：2026-12-04 17:45
// 修改内容：补充 src 别名，测试中可以直接按 tsconfig 的 baseUrl 方式引用源码。
export default defineConfig({
  resolve: {
    alias: {
      src: fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  test: {
    environment: 'jsdom',
    include: ['src/**/*.spec.ts'],
    globals: false,
  },
});
