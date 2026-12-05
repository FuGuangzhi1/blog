/// <reference types="vite/client" />

// 新增人：fgz
// 新增时间：2026-12-05 16:20
// 新增内容：Vite 环境变量类型声明，替代 CRA 的 react-app-env.d.ts。
interface ImportMetaEnv {
  readonly VITE_API_BASE_URL?: string;
  readonly VITE_IMG_BASE_URL?: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}
