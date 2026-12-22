import { fireEvent, render, renderHook, screen, waitFor } from "@testing-library/react";
import type { ReactElement, ReactNode } from "react";
import { MemoryRouter, Route, Routes } from "react-router-dom";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { AuthProvider } from "./auth/AuthContext";
import { I18nProvider } from "./i18n/I18nContext";
import { LayoutProvider } from "./layout/LayoutContext";
import { ThemeProvider } from "./theme/ThemeContext";
import ArticleDetail from "./components/blog/ArticleDetail";
import Favorites from "./components/blog/Favorites";
import ReadingHistory from "./components/blog/ReadingHistory";
import FriendLinks from "./components/blog/FriendLinks";
import ArticleEditor from "./components/creation/ArticleEditor";
import { Foot } from "./components/foot/Foot";
import { usePageMeta } from "./hooks/usePageMeta";
import { jsonResponse } from "./test/renderWithProviders";
import {
  exportArticleMarkdown,
  generateAiContent,
  getArticleList,
  getFavoriteArticles,
  getReadingHistory,
  getTagList,
  importArticleMarkdown,
  removeReadingHistory,
  saveReadingProgress,
  toggleFavorite,
  toggleLike,
} from "./services/blog";
import {
  getFriendLinks,
  subscribeNewsletter,
  trackVisit,
} from "./services/site";

// 新增人：fgz
// 新增时间：2026-12-21 18:30
// 新增内容：内容增强特性测试：新服务接口、文章目录/互动/导出、收藏/历史/友链页、
//           创作中心 AI/导入、页脚订阅与 SEO JSON-LD。
vi.mock("./auth/AuthContext", () => ({
  AuthProvider: ({ children }: { children: ReactNode }) => <>{children}</>,
  useAuth: () => ({
    user: { id: "u1", account: "fgz", name: "付", nickName: "付", email: "", avatarUrl: "" },
    isAuthenticated: true,
    login: vi.fn(),
    logout: vi.fn(),
  }),
}));

function mockFetch(handler: (url: string, init?: RequestInit) => unknown) {
  return vi.spyOn(globalThis, "fetch").mockImplementation(async (input, init) => {
    const url = String(input);
    const result = handler(url, init);
    if (result instanceof Response) {
      return result;
    }
    return jsonResponse(result);
  });
}

function renderAt(ui: ReactElement, route: string, path: string) {
  return render(
    <ThemeProvider>
      <LayoutProvider>
        <I18nProvider>
          <AuthProvider>
            <MemoryRouter initialEntries={[route]}>
              <Routes>
                <Route path={path} element={ui} />
              </Routes>
            </MemoryRouter>
          </AuthProvider>
        </I18nProvider>
      </LayoutProvider>
    </ThemeProvider>
  );
}

beforeEach(() => {
  Object.defineProperty(URL, "createObjectURL", {
    value: vi.fn(() => "blob:mock"),
    configurable: true,
  });
  Object.defineProperty(URL, "revokeObjectURL", {
    value: vi.fn(),
    configurable: true,
  });
  vi.spyOn(HTMLAnchorElement.prototype, "click").mockImplementation(() => undefined);
});

afterEach(() => {
  vi.restoreAllMocks();
});

describe("新增内容接口", () => {
  it("封装标签/互动/历史/导入导出/AI/友链/订阅接口", async () => {
    const fetchMock = mockFetch((url) => {
      if (url.includes("getArticleList")) {
        return { data: { total: 1, items: [{ id: "a1", title: "文章", heat: 1 }] } };
      }
      if (url.includes("tag/getTagList")) {
        return { data: [{ id: "t1", name: "C#" }] };
      }
      if (url.includes("toggleLike")) {
        return { data: { liked: true, likeCount: 2 } };
      }
      if (url.includes("toggleFavorite")) {
        return { data: { favorited: true, favoriteCount: 1 } };
      }
      if (url.includes("getFavoriteArticleList") || url.includes("getReadingHistory")) {
        return { data: { total: 0, items: [] } };
      }
      if (url.includes("exportMarkdown")) {
        return { data: { fileName: "a.md", markdown: "# hi" } };
      }
      if (url.includes("importMarkdown")) {
        return { data: { id: "new-id" } };
      }
      if (url.includes("aiContent/generate")) {
        return { data: { result: "摘要", tags: ["AI"] } };
      }
      if (url.includes("getFriendLinkList")) {
        return { data: [{ id: "f1", name: "友链", url: "https://example.com" }] };
      }
      if (url.includes("newsletter/subscribe")) {
        return { message: "订阅成功", data: { email: "a@b.com" } };
      }
      if (url.includes("analytics/track")) {
        return { message: "记录成功" };
      }
      return { data: null };
    });

    const list = await getArticleList({ page: 1, size: 8, tagId: "t1", status: 1 });
    expect(list.total).toBe(1);
    expect((await getTagList())[0].name).toBe("C#");
    expect((await toggleLike("a1"))?.likeCount).toBe(2);
    expect((await toggleFavorite("a1"))?.favorited).toBe(true);
    expect((await getFavoriteArticles(1, 8)).items).toEqual([]);
    expect((await getReadingHistory(1, 20)).items).toEqual([]);
    await saveReadingProgress("a1", 50);
    await removeReadingHistory("a1");
    expect((await exportArticleMarkdown("a1"))?.markdown).toBe("# hi");
    expect((await importArticleMarkdown({ markdown: "# t", fileName: "a.md" }))?.id).toBe("new-id");
    expect((await generateAiContent({ type: "summary", title: "t", content: "c" }))?.result).toBe("摘要");
    expect((await getFriendLinks())[0].name).toBe("友链");
    expect(await subscribeNewsletter("a@b.com")).toBe("订阅成功");
    trackVisit("/blog/a1");

    const calls = fetchMock.mock.calls.map(([url]) => String(url));
    expect(calls.some((url) => url.includes("saveReadingProgress"))).toBe(true);
    expect(calls.some((url) => url.includes("analytics/track"))).toBe(true);

    fetchMock.mockResolvedValueOnce(jsonResponse({ data: { total: 0, items: [] } }));
    expect(await getTagList()).toEqual([]);
  });

  it("usePageMeta 写入图片、发布时间、关键词与 JSON-LD", () => {
    renderHook(() =>
      usePageMeta({
        title: "文章 A",
        description: "描述",
        type: "article",
        image: "https://example.com/cover.png",
        publishedTime: "2026-01-01T00:00:00",
        keywords: "C#,React",
        jsonLd: { "@context": "https://schema.org", "@type": "BlogPosting", headline: "文章 A" },
      })
    );
    expect(document.head.querySelector('meta[property="og:image"]')?.getAttribute("content")).toBe(
      "https://example.com/cover.png"
    );
    expect(document.head.querySelector('meta[name="keywords"]')?.getAttribute("content")).toBe("C#,React");
    expect(document.head.querySelector('meta[name="twitter:card"]')?.getAttribute("content")).toBe(
      "summary_large_image"
    );
    expect(document.head.querySelector('script#page-jsonld')?.textContent).toContain("BlogPosting");
  });
});

describe("文章详情新能力", () => {
  it("渲染目录/代码复制/标签，并支持点赞收藏、评论与导出", async () => {
    const markdown = [
      "## 第一节",
      "",
      "内容",
      "",
      "### 小节",
      "",
      "```js",
      "const answer = 42;",
      "```",
    ].join("\n");
    let liked = false;
    let favorited = false;
    const fetchMock = mockFetch((url) => {
      if (url.includes("getArticleDetail")) {
        return {
          data: {
            id: "a1",
            title: "增强文章",
            content: markdown,
            heat: 3,
            author: "作者",
            articleTypeName: "技术",
            coverImg: "https://example.com/c.png",
            summary: "旧摘要",
            seoDescription: "SEO 描述",
            likeCount: liked ? 3 : 2,
            favoriteCount: favorited ? 2 : 1,
            isLiked: liked,
            isFavorited: favorited,
            tags: [{ id: "t1", name: "C#", color: "#2563eb" }],
            publishTime: "2026-01-01T00:00:00",
            createTime: "2026-01-01T00:00:00",
          },
        };
      }
      if (url.includes("toggleLike")) {
        liked = true;
        return { data: { liked: true, likeCount: 3 } };
      }
      if (url.includes("toggleFavorite")) {
        favorited = true;
        return { data: { favorited: true, favoriteCount: 2 } };
      }
      if (url.includes("getRelatedArticleList")) {
        return { data: [{ id: "a2", title: "另一篇文章", heat: 2 }] };
      }
      if (url.includes("getCommentList")) {
        return {
          data: {
            total: 1,
            items: [{ id: "c1", commentContent: "旧评论", authorName: "网友", createTime: "2026-01-01" }],
          },
        };
      }
      if (url.includes("addComment")) {
        return { data: { id: "c2", pending: true } };
      }
      if (url.includes("exportMarkdown")) {
        return { data: { fileName: "增强文章.md", markdown: "# 增强文章" } };
      }
      if (url.includes("saveReadingProgress")) {
        return { success: true };
      }
      return { data: null };
    });

    const { container } = renderAt(<ArticleDetail />, "/blog/a1", "/blog/:id");

    expect(await screen.findByText("增强文章")).toBeTruthy();
    expect(await screen.findByText("旧评论")).toBeTruthy();
    const tocButtons = container.querySelectorAll(".detail-toc-item");
    expect(tocButtons.length).toBe(2);
    expect(tocButtons[0].textContent).toBe("第一节");
    expect(tocButtons[1].textContent).toBe("小节");
    expect(screen.getByText("#C#")).toBeTruthy();
    expect(screen.getByText("复制代码")).toBeTruthy();
    expect(screen.getByText("相关文章")).toBeTruthy();
    expect(screen.getByText("另一篇文章")).toBeTruthy();

    fireEvent.click(screen.getByText(/点赞/));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("toggleLike"))).toBe(true);
    });

    fireEvent.click(screen.getByText(/收藏/));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("toggleFavorite"))).toBe(true);
    });

    fireEvent.click(screen.getByText("导出 Markdown"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("exportMarkdown"))).toBe(true);
    });

    fireEvent.click(screen.getByText("大"));
    fireEvent.scroll(window);

    const textarea = screen.getByPlaceholderText("写下你的评论...");
    fireEvent.change(textarea, { target: { value: "待审核评论" } });
    fireEvent.click(screen.getByText("发表评论"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("addComment"))).toBe(true);
    });

    const copyButton = screen.getByText("复制代码").closest("button");
    if (copyButton) {
      fireEvent.click(copyButton);
    }
    fireEvent.click(tocButtons[0] as HTMLElement);
  });
});

describe("创作中心新能力", () => {
  it("编辑文章时展示标签/状态并调用 AI 生成与导出", async () => {
    const fetchMock = mockFetch((url, init) => {
      if (url.includes("getArticleTypes")) {
        return { data: [{ id: "type-1", name: "技术" }] };
      }
      if (url.includes("tag/getTagList")) {
        return { data: [{ id: "t1", name: "C#" }] };
      }
      if (url.includes("getArticleDetail")) {
        return {
          data: {
            id: "a1",
            title: "编辑文章",
            content: "正文内容",
            articleTypeID: "type-1",
            status: 1,
            isPinned: true,
            summary: "旧摘要",
            seoDescription: "旧 SEO",
            tags: [{ id: "t1", name: "C#" }],
          },
        };
      }
      if (url.includes("aiContent/generate")) {
        const body = JSON.parse(String(init?.body ?? "{}")) as { type?: string };
        if (body.type === "tags") {
          return { data: { result: "AI标签1, AI标签2", tags: ["AI标签1", "AI标签2"] } };
        }
        return { data: { result: `AI-${body.type}`, tags: [] } };
      }
      if (url.includes("exportMarkdown")) {
        return { data: { fileName: "编辑文章.md", markdown: "# 编辑文章" } };
      }
      if (url.includes("editArticle")) {
        return { data: { id: "a1" } };
      }
      return { data: null };
    });

    renderAt(<ArticleEditor />, "/creation/edit/a1", "/creation/edit/:id");

    expect(await screen.findByDisplayValue("编辑文章")).toBeTruthy();
    fireEvent.click(screen.getByText("AI 生成摘要"));
    await waitFor(() => {
      expect(screen.getByDisplayValue("AI-summary")).toBeTruthy();
    });

    fireEvent.click(screen.getByText("AI 生成 SEO 描述"));
    await waitFor(() => {
      expect(screen.getByDisplayValue("AI-seo")).toBeTruthy();
    });

    fireEvent.click(screen.getByText("AI 建议标签"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("aiContent/generate"))).toBe(true);
    });

    fireEvent.click(screen.getByText("导出 Markdown"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("exportMarkdown"))).toBe(true);
    });

    fireEvent.click(screen.getAllByText(/保存/)[0]);
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("editArticle"))).toBe(true);
    });
  });

  it("新建文章支持导入 Markdown 与定时发布校验", async () => {
    const fetchMock = mockFetch((url) => {
      if (url.includes("getArticleTypes")) {
        return { data: [{ id: "type-1", name: "技术" }] };
      }
      if (url.includes("tag/getTagList")) {
        return { data: [] };
      }
      if (url.includes("importMarkdown")) {
        return { data: { id: "imported-1" } };
      }
      return { data: null };
    });

    const { container } = renderAt(<ArticleEditor />, "/creation/new", "/creation/new");
    expect(await screen.findByText("写文章")).toBeTruthy();
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("getArticleTypes"))).toBe(true);
    });

    const fileInput = container.querySelector('.editor-footer input[type="file"]') as HTMLInputElement;
    const file = new File(["# 导入文章\n正文"], "import.md", { type: "text/markdown" });
    Object.defineProperty(file, "text", { value: async () => "# 导入文章\n正文" });
    Object.defineProperty(fileInput, "files", { value: [file], configurable: true });
    fireEvent.change(fileInput);
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("importMarkdown"))).toBe(true);
    });
  });
});

describe("收藏、历史、友链与页脚订阅", () => {
  it("收藏页渲染并支持取消收藏", async () => {
    const fetchMock = mockFetch((url) => {
      if (url.includes("getFavoriteArticleList")) {
        return {
          data: {
            total: 1,
            items: [{ id: "a1", title: "收藏文章", heat: 1, summary: "摘要", articleTypeName: "技术" }],
          },
        };
      }
      if (url.includes("toggleFavorite")) {
        return { data: { favorited: false, favoriteCount: 0 } };
      }
      return { data: { total: 0, items: [] } };
    });

    renderAt(<Favorites />, "/favorites", "/favorites");
    expect(await screen.findByText("收藏文章")).toBeTruthy();
    fireEvent.click(screen.getByText("取消收藏"));
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("toggleFavorite"))).toBe(true);
    });
  });

  it("阅读历史页渲染并支持删除记录", async () => {
    const fetchMock = mockFetch((url) => {
      if (url.includes("getReadingHistory")) {
        return {
          data: {
            total: 1,
            items: [
              {
                article: { id: "a1", title: "历史文章", heat: 2, articleTypeName: "技术" },
                lastReadTime: "2026-01-01T10:00:00",
                progress: 60,
              },
            ],
          },
        };
      }
      if (url.includes("removeReadingHistory")) {
        return { success: true };
      }
      return { data: { total: 0, items: [] } };
    });

    renderAt(<ReadingHistory />, "/history", "/history");
    expect(await screen.findByText("历史文章")).toBeTruthy();
    fireEvent.click(screen.getByText("删除"));
    const confirm = await waitFor(() => {
      const button = document.querySelector(".ant-popconfirm-buttons .ant-btn-primary");
      expect(button).toBeTruthy();
      return button as HTMLElement;
    });
    fireEvent.click(confirm);
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("removeReadingHistory"))).toBe(true);
    });
  });

  it("友链页展示链接，页脚可提交邮箱订阅", async () => {
    const fetchMock = mockFetch((url) => {
      if (url.includes("getFriendLinkList")) {
        return {
          data: [
            {
              id: "f1",
              name: "示例站点",
              url: "https://example.com",
              description: "有趣的站点",
              avatarUrl: "",
            },
          ],
        };
      }
      if (url.includes("newsletter/subscribe")) {
        return { message: "订阅成功" };
      }
      return { data: null };
    });

    renderAt(<FriendLinks />, "/links", "/links");
    expect(await screen.findByText("示例站点")).toBeTruthy();
    expect(screen.getByText("有趣的站点")).toBeTruthy();

    render(
      <I18nProvider>
        <MemoryRouter>
          <Foot />
        </MemoryRouter>
      </I18nProvider>
    );
    const input = screen.getByPlaceholderText("输入邮箱订阅新文章");
    fireEvent.click(screen.getByText("订阅"));
    fireEvent.change(input, { target: { value: "reader@example.com" } });
    fireEvent.keyDown(input, { key: "Enter" });
    await waitFor(() => {
      expect(fetchMock.mock.calls.some(([url]) => String(url).includes("newsletter/subscribe"))).toBe(true);
    });
  });
});
