// 修改人：fgz
// 修改时间：2026-12-04 11:15
// 修改内容：antd 6 的 ConfigProvider.config 不再接受 primaryColor，旧的动态换色方式失效。
//           主题（浅色/深色/跟随系统 + 主题色）统一由 theme/ThemeContext.tsx 通过
//           ConfigProvider 的 theme.token 管理；此文件保留空导出以兼容历史引用。
export {};
