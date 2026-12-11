import { cleanup } from "@testing-library/react";
import { afterEach, vi } from "vitest";

// 修改人：fgz
// 修改时间：2026-12-10 20:47
// 修改内容：globals=false 时 Testing Library 不会自动 cleanup，这里统一在每个用例后卸载组件。
afterEach(() => {
  cleanup();
});

// 新增人：fgz
// 新增时间：2026-12-04 17:55
// 新增内容：Vitest 通用 DOM polyfill。antd 的响应式组件依赖 matchMedia/ResizeObserver，
//           jsdom 默认没有实现，补上后组件测试才能正常渲染。
if (!window.matchMedia) {
  Object.defineProperty(window, "matchMedia", {
    writable: true,
    value: vi.fn().mockImplementation((query: string) => ({
      matches: false,
      media: query,
      onchange: null,
      addListener: vi.fn(),
      removeListener: vi.fn(),
      addEventListener: vi.fn(),
      removeEventListener: vi.fn(),
      dispatchEvent: vi.fn(),
    })),
  });
}

if (!globalThis.ResizeObserver) {
  class ResizeObserverStub {
    observe(): void {}
    unobserve(): void {}
    disconnect(): void {}
  }
  globalThis.ResizeObserver = ResizeObserverStub as unknown as typeof ResizeObserver;
}
