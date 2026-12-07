import { describe, expect, it } from "vitest";
import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import ForgotPassword from "./ForgotPassword";
import { I18nProvider } from "../../i18n/I18nContext";

// 新增人：fgz
// 新增时间：2026-12-07 17:35
// 新增内容：账号找回页基础渲染测试，确保路由/表单入口存在。
describe("ForgotPassword", () => {
  it("渲染邮箱验证步骤", () => {
    render(
      <MemoryRouter>
        <I18nProvider>
          <ForgotPassword />
        </I18nProvider>
      </MemoryRouter>
    );

    expect(screen.getByRole("heading", { level: 1 }).textContent).toContain("找回密码");
    expect(screen.getByRole("button", { name: "发送验证码" })).toBeTruthy();
  });
});
