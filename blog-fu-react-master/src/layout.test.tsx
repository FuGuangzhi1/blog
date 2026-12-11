import { fireEvent, render, screen } from "@testing-library/react";
import { useEffect } from "react";
import { describe, expect, it } from "vitest";
import { AppShell } from "./layout/AppShell";
import { Brand } from "./layout/Brand";
import { LayoutProvider, useLayoutConfig } from "./layout/LayoutContext";
import { MobileNav } from "./layout/MobileNav";
import { PageTopBar } from "./layout/PageTopBar";
import { SettingsDrawer } from "./layout/SettingsDrawer";
import { SideNav } from "./layout/SideNav";
import { TopNav } from "./layout/TopNav";
import { UserActions } from "./layout/UserActions";
import { ThemeProvider } from "./theme/ThemeContext";
import { I18nProvider } from "./i18n/I18nContext";
import { renderWithProviders } from "./test/renderWithProviders";

function OpenedSettings() {
  const { openSettings } = useLayoutConfig();
  useEffect(() => {
    openSettings();
  }, [openSettings]);
  return <SettingsDrawer />;
}

// 新增人：fgz
// 新增时间：2026-12-10 21:00
// 新增内容：布局组件渲染与交互测试，覆盖顶栏/侧栏/移动导航/设置抽屉与用户操作。
describe("布局组件", () => {
  it("renders navigation shells and settings", () => {
    const { container } = renderWithProviders(
      <div>
        <AppShell />
        <TopNav />
        <SideNav />
        <MobileNav />
        <SettingsDrawer />
        <PageTopBar />
        <UserActions />
        <Brand />
      </div>,
      "/main"
    );
    expect(container.querySelector(".app-shell")).toBeTruthy();
  });

  it("renders opened settings drawer content", () => {
    render(
      <ThemeProvider>
        <LayoutProvider>
          <I18nProvider>
            <OpenedSettings />
          </I18nProvider>
        </LayoutProvider>
      </ThemeProvider>
    );
    expect(screen.getAllByRole("button").length).toBeGreaterThan(0);
    fireEvent.click(screen.getAllByRole("button")[0]);
  });
});
