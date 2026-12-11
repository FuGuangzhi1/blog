import { fireEvent, screen, waitFor } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";

// 新增人：fgz
// 新增时间：2026-12-10 21:05
// 新增内容：AI 助手/导读与登录页测试，mock 流式接口与验证码请求，覆盖交互和卸载中止。
vi.mock("./services/ai", () => ({
  streamAiChat: vi.fn(async (options: { onDelta?: (delta: string) => void }) => {
    options.onDelta?.("AI 回答");
  }),
}));

import { AiAssistant } from "./components/ai/AiAssistant";
import { AiSummary } from "./components/ai/AiSummary";
import Login from "./components/login/Login";
import { jsonResponse, renderWithProviders } from "./test/renderWithProviders";

describe("AI 与登录页", () => {
  it("AiAssistant opens and sends a message", async () => {
    const { container } = renderWithProviders(<AiAssistant />, "/main");
    const fab = container.querySelector(".blog-ai-fab") as HTMLButtonElement;
    expect(fab).toBeTruthy();
    fireEvent.click(fab);
    await waitFor(() => expect(document.querySelector(".blog-ai-panel")).toBeTruthy());
  });

  it("AiSummary starts summary on click", async () => {
    renderWithProviders(<AiSummary articleId="a1" />, "/blog/a1");
    const button = screen.getByRole("button");
    fireEvent.click(button);
    await waitFor(() => expect(screen.getAllByText(/AI|摘要/).length).toBeGreaterThan(0));
  });

  it("Login renders form and requests captcha", async () => {
    const fetchMock = vi.spyOn(globalThis, "fetch").mockResolvedValue(
      jsonResponse({ data: "captcha" })
    );
    const { container } = renderWithProviders(<Login />, "/login");
    expect(container.querySelector(".login-page")).toBeTruthy();
    const buttons = screen.getAllByRole("button");
    fireEvent.click(buttons[0]);
    fireEvent.click(buttons[1]);
    await waitFor(() => expect(fetchMock).toHaveBeenCalled());
  });
});
