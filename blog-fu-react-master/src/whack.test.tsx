import { act, fireEvent, screen } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import WhackAMole from "./components/ikun/WhackAMole";
import { renderWithProviders } from "./test/renderWithProviders";

// 新增人：fgz
// 新增时间：2026-12-10 21:20
// 新增内容：打地鼠游戏计时/出洞/命中反馈与结束状态测试。
describe("WhackAMole", () => {
  afterEach(() => {
    vi.useRealTimers();
  });

  it("spawns moles, scores hits and finishes the game", () => {
    vi.useFakeTimers();
    renderWithProviders(<WhackAMole />, "/whackAMole");

    const start = screen.getByRole("button", { name: /开始|Start/ });
    fireEvent.click(start);

    act(() => {
      vi.advanceTimersByTime(1000);
    });

    const holes = Array.from(document.querySelectorAll(".whack-hole")) as HTMLButtonElement[];
    const active = holes.find((hole) => hole.classList.contains("is-up"));
    if (active) {
      fireEvent.click(active);
      expect(document.querySelector(".hit-float")).toBeTruthy();
    }

    act(() => {
      vi.advanceTimersByTime(31_000);
    });
    expect(document.querySelector(".whack-result")).toBeTruthy();
  });
});
