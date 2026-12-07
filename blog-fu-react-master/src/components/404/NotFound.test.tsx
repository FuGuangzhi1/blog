import { describe, expect, it } from "vitest";
import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { NotFound } from "./NotFound";
import { I18nProvider } from "../../i18n/I18nContext";

// 新增人：fgz
// 新增时间：2026-12-07 11:52
// 新增内容：404 页可访问性回归测试，确保错误标题是一级标题且提供返回入口。
describe("NotFound", () => {
  it("渲染 h1 与返回首页链接", () => {
    render(
      <MemoryRouter>
        <I18nProvider>
          <NotFound />
        </I18nProvider>
      </MemoryRouter>
    );

    const heading = screen.getByRole("heading", { level: 1 });
    expect(heading.textContent).toContain("404");
    expect(screen.getByRole("link", { name: "返回首页" })).toBeTruthy();
  });
});
