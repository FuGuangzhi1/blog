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
