import { Outlet } from "react-router-dom";
import { Foot } from "../components/foot/Foot";
import { MobileNav } from "./MobileNav";
import { PageTopBar } from "./PageTopBar";
import { SettingsDrawer } from "./SettingsDrawer";
import { SideNav } from "./SideNav";
import { TopNav } from "./TopNav";
import { useLayoutConfig } from "./LayoutContext";
import { AiAssistant } from "../components/ai/AiAssistant";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:45
// 新增内容：应用外壳。根据布局配置在顶部导航、侧边导航、混合导航之间切换，
//           移动端统一使用 MobileNav，并挂载外观设置抽屉。
export function AppShell() {
  const { layout } = useLayoutConfig();
  const isSide = layout.navMode === "side";
  const isMix = layout.navMode === "mix";

  return (
    <div className={`app-shell app-shell-${layout.navMode}`}>
      <div className="app-backdrop" aria-hidden="true">
        <span className="backdrop-orb backdrop-orb-a" />
        <span className="backdrop-orb backdrop-orb-b" />
        <span className="backdrop-orb backdrop-orb-c" />
        <span className="backdrop-grid" />
      </div>

      <MobileNav />

      {layout.navMode === "top" ? <TopNav /> : null}
      {isMix ? <TopNav mix /> : null}
      {isSide ? <SideNav withBrand /> : null}
      {isMix ? <SideNav withBrand={false} /> : null}

      <div className="app-main">
        {isSide ? <PageTopBar /> : null}
        <main className="page-container">
          <Outlet />
        </main>
        <Foot />
      </div>

      <SettingsDrawer />
      {/* 新增人：fgz 新增时间：2026-12-05 10:30 新增内容：博客前台 AI 助手 */}
      <AiAssistant />
    </div>
  );
}
