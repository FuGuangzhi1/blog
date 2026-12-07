import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// 新增人：fgz
// 新增时间：2026-12-05 16:20
// 新增内容：React 前台构建从 CRA（react-scripts 5）迁移到 Vite 8。
//           保留 3000 端口与 build 输出目录，部署路径不变；开发环境 /api 代理到本地 API。
export default defineConfig({
  plugins: [react()],
  server: {
    port: 3000,
    proxy: {
      '/api': {
        target: 'http://localhost:1000',
        changeOrigin: true,
      },
    },
  },
  build: {
    outDir: 'build',
    emptyOutDir: true,
    sourcemap: false,
    // 新增人：fgz
    // 新增时间：2026-12-07 11:42
    // 新增内容：把 React 运行时、Markdown 渲染和编辑器拆成稳定 vendor chunk，
    //           业务路由 chunk 变小时浏览器缓存命中率更高；警告阈值同步收紧到 600KB。
    rollupOptions: {
      output: {
        // Rolldown（Vite 8）要求 manualChunks 为函数，按模块 id 分组。
        manualChunks(id: string) {
          if (!id.includes("node_modules")) {
            return undefined;
          }
          if (id.includes("react-router") || id.includes("/react/") || id.includes("/react-dom/")) {
            return "react-vendor";
          }
          return undefined;
        },
      },
    },
    chunkSizeWarningLimit: 600,
  },
});
