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
    setupFiles: ['./src/test/setup.ts'],
    globals: false,
    // 新增人：fgz
    // 新增时间：2026-12-08 14:10
    // 修改人：fgz
    // 修改时间：2026-12-10 22:40
    // 修改内容：门槛按加入全部源码后的实测基线设置（当前 lines 48%+、branches 35%+、functions 40%+），
    //           后续补组件测试再逐级提高。
    coverage: {
      provider: 'v8',
      reporter: ['text-summary', 'lcov'],
      reportsDirectory: './coverage',
      // 修改人：fgz
      // 修改时间：2026-12-10 18:35
      // 修改内容：覆盖率统计包含所有源码文件，避免只统计被测试加载的文件导致虚高。
      include: ['src/**/*.ts'],
      exclude: ['src/**/*.spec.ts', 'src/**/*.d.ts', 'src/test/**', 'src/environments/**'],
      thresholds: {
        statements: 45,
        branches: 34,
        functions: 38,
        lines: 45,
      },
    },
  },
});
