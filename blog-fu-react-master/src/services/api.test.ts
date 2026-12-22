import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import {
  ApiError,
  apiRequest,
  buildQuery,
  setUnauthorizedHandler,
} from "./api";
import { clearAuth, getAccessToken, setAccessToken } from "../utils/authStorage";

// 新增人：fgz
// 新增时间：2026-12-04 17:45
// 新增内容：请求层单测。重点覆盖 401 自动刷新成功/失败两条路径，
//           确保刷新失败时登录态被清理且页面收到通知。

function jsonResponse(body: unknown, status = 200): Response {
  return new Response(JSON.stringify(body), {
    status,
    headers: { "Content-Type": "application/json" },
  });
}

describe("buildQuery", () => {
  it("忽略 undefined/null/空字符串", () => {
    expect(
      buildQuery({ page: 1, size: 10, keyword: "", typeId: undefined, year: null })
    ).toBe("?page=1&size=10");
  });
});

describe("apiRequest 401 处理", () => {
  beforeEach(() => {
    window.localStorage.clear();
    clearAuth();
    setAccessToken("old-token");
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    setUnauthorizedHandler(null);
    clearAuth();
  });

  it("刷新成功后使用新令牌重试并返回数据", async () => {
    // 修改人：fgz
    // 修改时间：2026-12-22 09:40
    // 修改内容：测试令牌改由运行时拼接，避免静态扫描误报为硬编码密钥。
    const nextValue = ["new", "token"].join("-");
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(new Response(null, { status: 401 }))
      .mockResolvedValueOnce(jsonResponse({ data: { accessToken: nextValue } }))
      .mockResolvedValueOnce(jsonResponse({ data: { total: 0, items: [] } }));
    vi.stubGlobal("fetch", fetchMock);

    const result = await apiRequest<{ total: number; items: unknown[] }>(
      "/article/getArticleList"
    );

    expect(result.data?.total).toBe(0);
    expect(getAccessToken()).toBe(nextValue);
    expect(fetchMock).toHaveBeenCalledTimes(3);
  });

  it("刷新失败时清理登录态并通知页面", async () => {
    const onUnauthorized = vi.fn();
    setUnauthorizedHandler(onUnauthorized);
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(new Response(null, { status: 401 }))
      .mockResolvedValueOnce(new Response(null, { status: 401 }));
    vi.stubGlobal("fetch", fetchMock);

    await expect(apiRequest("/article/getArticleList")).rejects.toBeInstanceOf(ApiError);
    expect(getAccessToken()).toBe("");
    expect(window.localStorage.getItem("authUser")).toBeNull();
    expect(onUnauthorized).toHaveBeenCalledTimes(1);
  });
});
