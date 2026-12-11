import { render } from "@testing-library/react";
import type { ReactElement } from "react";
import { MemoryRouter } from "react-router-dom";
import { I18nProvider } from "../i18n/I18nContext";
import { AuthProvider } from "../auth/AuthContext";
import { ThemeProvider } from "../theme/ThemeContext";
import { LayoutProvider } from "../layout/LayoutContext";

// 新增人：fgz
// 新增时间：2026-12-10 20:45
// 新增内容：React 页面测试统一 Provider 包装，避免每个用例重复 I18n/Auth/Theme/Layout/Router。
export function renderWithProviders(ui: ReactElement, route = "/") {
  return render(
    <ThemeProvider>
      <LayoutProvider>
        <I18nProvider>
          <AuthProvider>
            <MemoryRouter initialEntries={[route]}>{ui}</MemoryRouter>
          </AuthProvider>
        </I18nProvider>
      </LayoutProvider>
    </ThemeProvider>
  );
}

export function jsonResponse(body: unknown, status = 200): Response {
  return {
    ok: status >= 200 && status < 300,
    status,
    headers: new Headers({ "Content-Type": "application/json" }),
    json: async () => body,
    text: async () => JSON.stringify(body),
    blob: async () => new Blob([JSON.stringify(body)]),
  } as Response;
}
