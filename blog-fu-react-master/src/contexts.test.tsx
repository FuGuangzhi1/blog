import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { AuthProvider, useAuth } from "./auth/AuthContext";
import { LayoutProvider, useLayoutConfig } from "./layout/LayoutContext";
import { ThemeProvider, useTheme } from "./theme/ThemeContext";

// 新增人：fgz
// 新增时间：2026-12-10 21:12
// 新增内容：主题/布局/认证 Context 的 setter/reset/logout 测试，覆盖 Provider 内部状态分支。
function ThemeProbe() {
  const theme = useTheme();
  return (
    <div>
      <span>{theme.mode}</span>
      <span>{theme.primaryColor}</span>
      <button onClick={() => theme.setMode("dark")}>dark</button>
      <button onClick={() => theme.setMode("system")}>system</button>
      <button onClick={() => theme.setPrimaryColor("#123456")}>color</button>
      <button onClick={() => theme.resetTheme()}>reset</button>
    </div>
  );
}

function LayoutProbe() {
  const layout = useLayoutConfig();
  return (
    <div>
      <span>{layout.layout.navMode}</span>
      <span>{String(layout.settingsOpen)}</span>
      <button onClick={() => layout.setLayout({ navMode: "side", density: 'compact' })}>side</button>
      <button onClick={layout.openSettings}>open</button>
      <button onClick={layout.closeSettings}>close</button>
      <button onClick={layout.resetLayout}>reset</button>
    </div>
  );
}

function AuthProbe() {
  const auth = useAuth();
  return (
    <div>
      <span>{String(auth.isAuthenticated)}</span>
      <button onClick={auth.logout}>logout</button>
    </div>
  );
}

describe("Context Providers", () => {
  it("ThemeProvider updates mode and color", () => {
    render(
      <ThemeProvider>
        <ThemeProbe />
      </ThemeProvider>
    );
    fireEvent.click(screen.getByText("dark"));
    expect(document.documentElement.dataset.theme).toBe("dark");
    fireEvent.click(screen.getByText("color"));
    expect(document.documentElement.style.getPropertyValue("--theme-primary")).toBe("#123456");
    fireEvent.click(screen.getByText("reset"));
  });

  it("LayoutProvider updates layout and settings visibility", () => {
    render(
      <LayoutProvider>
        <LayoutProbe />
      </LayoutProvider>
    );
    fireEvent.click(screen.getByText("side"));
    expect(document.documentElement.dataset.navMode).toBe("side");
    fireEvent.click(screen.getByText("open"));
    expect(screen.getByText("true")).toBeTruthy();
    fireEvent.click(screen.getByText("close"));
    fireEvent.click(screen.getByText("reset"));
  });

  it("AuthProvider logout clears state", () => {
    const fetchMock = vi.spyOn(globalThis, "fetch").mockResolvedValue({} as Response);
    render(
      <AuthProvider>
        <AuthProbe />
      </AuthProvider>
    );
    fireEvent.click(screen.getByText("logout"));
    expect(fetchMock).toHaveBeenCalled();
    expect(screen.getByText("false")).toBeTruthy();
    fetchMock.mockRestore();
  });
});
