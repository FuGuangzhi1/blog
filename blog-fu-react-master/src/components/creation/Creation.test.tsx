import { expect, it, vi } from "vitest";
import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import Creation from "./Creation";
import { getArticleList } from "../../services/blog";

// 新增人：fgz
// 新增时间：2026-12-04 17:55
// 新增内容：创作中心单测，确保请求按当前登录用户过滤，避免把全站文章当成“我的文章”。
vi.mock("../../services/blog", () => ({
  getArticleList: vi.fn(),
  removeArticle: vi.fn(),
}));

vi.mock("../../auth/AuthContext", () => ({
  useAuth: () => ({ user: { id: "user-1", account: "fgz" } }),
}));

vi.mock("../../i18n/I18nContext", () => ({
  useI18n: () => ({ t: (key: string) => key }),
}));

it("加载文章时携带当前用户 authorId", async () => {
  vi.mocked(getArticleList).mockResolvedValue({ total: 0, items: [] });

  render(
    <MemoryRouter>
      <Creation />
    </MemoryRouter>
  );

  await vi.waitFor(() => {
    expect(getArticleList).toHaveBeenCalledWith(
      expect.objectContaining({ authorId: "user-1" })
    );
  });
  expect(screen.getByText("creation.title")).toBeTruthy();
});
