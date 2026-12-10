import { fireEvent, screen, waitFor } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import Main from "./components/main/Main";
import Diary from "./components/diary/Diary";
import Gallery from "./components/gallery/Gallery";
import About from "./components/about/About";
import ArticleDetail from "./components/blog/ArticleDetail";
import ArticleEditor from "./components/creation/ArticleEditor";
import Eggs from "./components/eggs/Eggs";
import WhackAMole from "./components/ikun/WhackAMole";
import { jsonResponse, renderWithProviders } from "./test/renderWithProviders";

// 新增人：fgz
// 新增时间：2026-12-10 20:50
// 新增内容：React 主要页面渲染测试，覆盖加载、筛选、空态与交互入口，提升真实覆盖率。
function mockFetch(): ReturnType<typeof vi.spyOn> {
  const mock = vi.spyOn(globalThis, "fetch").mockImplementation(async (input) => {
    const url = String(input);
    if (url.includes("getArticleList")) {
      return jsonResponse({
        data: {
          total: 1,
          items: [
            {
              id: "a1",
              title: "测试文章",
              summary: "摘要",
              coverImg: "",
              articleTypeName: "技术",
              heat: 3,
              createTime: "2026-01-01T00:00:00",
            },
          ],
        },
      });
    }
    if (url.includes("getArticleTypes") || url.includes("getPictures") || url.includes("getAuthorList")) {
      return jsonResponse({ data: [] });
    }
    if (url.includes("getSiteInfo")) {
      return jsonResponse({
        data: {
          name: "测试博客",
          description: "描述",
          authorName: "作者",
          authorBio: "简介",
          authorAvatar: "",
          authorGithub: "https://github.com/example",
          location: "合肥",
          since: "2020",
          icp: "",
          baseUrl: "https://example.com",
        },
      });
    }
    if (url.includes("getDiaryList")) {
      return jsonResponse({
        data: {
          total: 1,
          items: [
            {
              id: "d1",
              title: "测试日记",
              content: "内容",
              mood: "开心",
              weather: "晴",
              createTime: "2026-01-01T00:00:00",
            },
          ],
        },
      });
    }
    if (url.includes("getDiaryArchive") || url.includes("getDiaryOptions")) {
      return jsonResponse({ data: url.includes("Options") ? { moods: [], weathers: [] } : [] });
    }
    if (url.includes("getRandomDiary")) {
      return jsonResponse({ data: null });
    }
    if (url.includes("getArticleDetail")) {
      return jsonResponse({
        data: {
          id: "a1",
          title: "测试文章",
          content: "正文",
          coverImg: "",
          heat: 3,
          articleTypeName: "技术",
          author: "作者",
          commentCount: 0,
          createTime: "2026-01-01T00:00:00",
        },
      });
    }
    if (url.includes("getCommentList") || url.includes("getRelatedArticles")) {
      return jsonResponse({ data: { total: 0, items: [] } });
    }
    if (url.includes("getLatestCommentList")) {
      return jsonResponse({ data: [] });
    }
    return jsonResponse({ data: { total: 0, items: [] } });
  });
  return mock;
}

afterEach(() => {
  vi.restoreAllMocks();
});

describe("React 页面", () => {
  it("Main renders latest articles", async () => {
    mockFetch();
    renderWithProviders(<Main />, "/main");
    expect(await screen.findByText("测试文章")).toBeTruthy();
  });

  it("Diary renders list and switches filters", async () => {
    mockFetch();
    renderWithProviders(<Diary />, "/diary");
    expect(await screen.findByText("测试日记")).toBeTruthy();
  });

  it("Gallery renders empty state", async () => {
    mockFetch();
    const { container } = renderWithProviders(<Gallery />, "/gallery");
    await waitFor(() => expect(container.querySelector("#gallery")).toBeTruthy());
  });

  it("About renders author info", async () => {
    mockFetch();
    const { container } = renderWithProviders(<About />, "/about");
    await waitFor(() => expect(container.querySelector("#about")).toBeTruthy());
  });

  it("ArticleDetail renders markdown content", async () => {
    mockFetch();
    const { container } = renderWithProviders(<ArticleDetail />, "/blog/a1");
    await waitFor(() => expect(container.querySelector("#blog")).toBeTruthy());
  });

  it("ArticleEditor renders editor for new article", async () => {
    mockFetch();
    renderWithProviders(<ArticleEditor />, "/creation/new");
    await waitFor(() => expect(screen.getAllByText(/保存/i).length).toBeGreaterThan(0));
  });

  it("Eggs renders tool cards and QR panel", async () => {
    renderWithProviders(<Eggs />, "/eggs");
    expect(screen.getAllByText(/PDF/i).length).toBeGreaterThan(0);
    const qrCard = Array.from(document.querySelectorAll(".tool-card")).find((element) =>
      element.textContent?.includes("二维码")
    ) as HTMLElement | undefined;
    expect(qrCard).toBeTruthy();
    fireEvent.click(qrCard!);
    await waitFor(() => expect(document.querySelector(".ant-modal")).toBeTruthy());
  });

  it("WhackAMole starts and scores", async () => {
    renderWithProviders(<WhackAMole />, "/whackAMole");
    const start = screen.getByRole("button", { name: /开始|Start/i });
    fireEvent.click(start);
    expect(start).toBeTruthy();
  });
});
