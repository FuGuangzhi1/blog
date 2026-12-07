import { afterEach, describe, expect, it, vi } from "vitest";
import { cleanup, render, screen } from "@testing-library/react";
import { MemoryRouter, Route, Routes } from "react-router-dom";
import { RequireAuth } from "./RequireAuth";

// 新增人：fgz
// 新增时间：2026-12-07 11:50
// 新增内容：路由守卫测试，确认未登录跳转登录页、已登录渲染受保护内容。
const authState = vi.hoisted(() => ({ isAuthenticated: false }));

vi.mock("./AuthContext", () => ({
  useAuth: () => authState,
}));

afterEach(() => {
  cleanup();
});

function renderProtectedRoute(): void {
  render(
    <MemoryRouter initialEntries={["/creation?tab=draft"]}>
      <Routes>
        <Route
          path="/creation"
          element={
            <RequireAuth>
              <div>protected-content</div>
            </RequireAuth>
          }
        />
        <Route path="/login" element={<div>login-page</div>} />
      </Routes>
    </MemoryRouter>
  );
}

describe("RequireAuth", () => {
  it("未登录时重定向到登录页", () => {
    authState.isAuthenticated = false;
    renderProtectedRoute();

    expect(screen.getByText("login-page")).toBeTruthy();
    expect(screen.queryByText("protected-content")).toBeNull();
  });

  it("已登录时渲染子内容", () => {
    authState.isAuthenticated = true;
    renderProtectedRoute();

    expect(screen.getByText("protected-content")).toBeTruthy();
    expect(screen.queryByText("login-page")).toBeNull();
  });
});
