import { AppShell } from "../../layout/AppShell";

// 修改人：fgz
// 修改时间：2026-12-04 11:46
// 修改内容：布局外壳重构。原 Home 只负责 Header + Outlet + Foot，
//           现在由 AppShell 根据可配置布局渲染顶部/侧边/混合导航。
export default function Home() {
  return <AppShell />;
}
