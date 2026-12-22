import React from 'react';
import ReactDOM from 'react-dom/client';
import './index.css';
import App from './App';

// 修改人：fgz
// 修改时间：2026-12-05 16:20
// 修改内容：Vite 迁移后移除 CRA 专用的 reportWebVitals，入口只负责挂载应用。
const root = ReactDOM.createRoot(
  document.getElementById('root') as HTMLElement
);
root.render(
  <React.StrictMode>
    <App />
  </React.StrictMode>
);

// 新增人：fgz
// 新增时间：2026-12-21 18:10
// 新增内容：生产环境注册 PWA Service Worker，支持离线外壳与静态资源缓存。
if ('serviceWorker' in navigator && import.meta.env.PROD) {
  window.addEventListener('load', () => {
    navigator.serviceWorker.register('/sw.js').catch(() => undefined);
  });
}
