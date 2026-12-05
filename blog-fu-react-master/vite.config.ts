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
    chunkSizeWarningLimit: 1200,
  },
});
