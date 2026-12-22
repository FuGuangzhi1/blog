import {
  AiGenerateResult,
  ArchiveItem,
  ArticleDetail,
  ArticleExportResult,
  ArticleItem,
  ArticleSaveParams,
  ArticleType,
  CommentItem,
  FavoriteResult,
  LikeResult,
  PagedResult,
  ReadingHistoryItem,
  TagItem,
  TokenResult,
} from "../types/blog";
import { apiRequest, buildQuery } from "./api";

// 新增人：fgz
// 新增时间：2026-12-04 10:20
// 新增内容：登录、文章、评论接口封装，组件不再直接拼 URL。

export interface LoginParams {
  emailOrAccount: string;
  password: string;
  verificationCode: string;
  verificationCodeKey: string;
}

export function login(params: LoginParams): Promise<TokenResult | undefined> {
  return apiRequest<TokenResult>("account/loginNeedVerificationCode", {
    method: "POST",
    body: JSON.stringify(params),
  }).then((result) => result.data);
}

export function getArticleList(params: {
  page: number;
  size: number;
  keyword?: string;
  typeId?: string;
  tagId?: string;
  year?: number;
  month?: number;
  authorId?: string;
  status?: number;
}): Promise<PagedResult<ArticleItem>> {
  return apiRequest<PagedResult<ArticleItem>>(
    `article/getArticleList${buildQuery(params)}`
  ).then((result) => result.data ?? { total: 0, items: [] });
}

export function getArticleArchive(): Promise<ArchiveItem[]> {
  return apiRequest<ArchiveItem[]>("article/getArticleArchive").then(
    (result) => result.data ?? []
  );
}

export function getRelatedArticles(
  id: string,
  size = 5
): Promise<ArticleItem[]> {
  return apiRequest<ArticleItem[]>(
    `article/getRelatedArticleList${buildQuery({ id, size })}`
  ).then((result) => result.data ?? []);
}

export function getLatestComments(size = 10): Promise<CommentItem[]> {
  return apiRequest<CommentItem[]>(
    `comment/getLatestCommentList${buildQuery({ size })}`
  ).then((result) => result.data ?? []);
}

export function getArticleDetail(
  id: string,
  increaseHeat = true
): Promise<ArticleDetail | undefined> {
  return apiRequest<ArticleDetail>(
    `article/getArticleDetail${buildQuery({ id, increaseHeat })}`
  ).then((result) => result.data);
}

export function getArticleTypes(): Promise<ArticleType[]> {
  return apiRequest<ArticleType[]>("article/getArticleTypes").then(
    (result) => result.data ?? []
  );
}

function toArticlePayload(params: ArticleSaveParams): Record<string, unknown> {
  return {
    title: params.title,
    coverImg: params.coverImg,
    content: params.content,
    articleTypeID: params.articleTypeID,
    status: params.status,
    publishTime: params.publishTime,
    isPinned: params.isPinned,
    summary: params.summary,
    seoDescription: params.seoDescription,
    tagNames: params.tagNames,
  };
}

export function addArticle(params: ArticleSaveParams): Promise<{ id: string } | undefined> {
  return apiRequest<{ id: string }>("article/addArticle", {
    method: "POST",
    body: JSON.stringify(toArticlePayload(params)),
  }).then((result) => result.data);
}

export function editArticle(params: ArticleSaveParams): Promise<{ id: string } | undefined> {
  return apiRequest<{ id: string }>("article/editArticle", {
    method: "PUT",
    body: JSON.stringify({ id: params.id, ...toArticlePayload(params) }),
  }).then((result) => result.data);
}

export function removeArticle(id: string): Promise<unknown> {
  return apiRequest(`article/removeArticle${buildQuery({ id })}`, {
    method: "DELETE",
  });
}

export function getCommentList(
  articleId: string,
  page = 1,
  size = 50
): Promise<PagedResult<CommentItem>> {
  return apiRequest<PagedResult<CommentItem>>(
    `comment/getCommentList${buildQuery({ articleId, page, size })}`
  ).then((result) => result.data ?? { total: 0, items: [] });
}

export function addComment(
  articleId: string,
  content: string
): Promise<{ id?: string; pending: boolean }> {
  return apiRequest<{ id: string; pending?: boolean }>("comment/addComment", {
    method: "POST",
    body: JSON.stringify({ articleID: articleId, commentContent: content }),
  }).then((result) => ({
    id: result.data?.id,
    pending: Boolean(result.data?.pending),
  }));
}

// 新增人：fgz
// 新增时间：2026-12-21 18:10
// 新增内容：标签、点赞收藏、阅读历史、Markdown 导入导出与 AI 写作辅助接口。

export function getTagList(): Promise<TagItem[]> {
  return apiRequest<TagItem[]>("tag/getTagList").then((result) =>
    Array.isArray(result.data) ? result.data : []
  );
}

export function toggleLike(articleId: string): Promise<LikeResult | undefined> {
  return apiRequest<LikeResult>(
    `article/toggleLike${buildQuery({ articleId })}`,
    { method: "POST" }
  ).then((result) => result.data);
}

export function toggleFavorite(articleId: string): Promise<FavoriteResult | undefined> {
  return apiRequest<FavoriteResult>(
    `article/toggleFavorite${buildQuery({ articleId })}`,
    { method: "POST" }
  ).then((result) => result.data);
}

export function getFavoriteArticles(
  page: number,
  size: number
): Promise<PagedResult<ArticleItem>> {
  return apiRequest<PagedResult<ArticleItem>>(
    `article/getFavoriteArticleList${buildQuery({ page, size })}`
  ).then((result) => result.data ?? { total: 0, items: [] });
}

export function getReadingHistory(
  page: number,
  size: number
): Promise<PagedResult<ReadingHistoryItem>> {
  return apiRequest<PagedResult<ReadingHistoryItem>>(
    `article/getReadingHistory${buildQuery({ page, size })}`
  ).then((result) => result.data ?? { total: 0, items: [] });
}

export function saveReadingProgress(articleId: string, progress: number): Promise<unknown> {
  return apiRequest("article/saveReadingProgress", {
    method: "POST",
    body: JSON.stringify({ articleID: articleId, progress }),
  });
}

export function removeReadingHistory(articleId: string): Promise<unknown> {
  return apiRequest(`article/removeReadingHistory${buildQuery({ articleId })}`, {
    method: "DELETE",
  });
}

export function exportArticleMarkdown(id: string): Promise<ArticleExportResult | undefined> {
  return apiRequest<ArticleExportResult>(
    `article/exportMarkdown${buildQuery({ id })}`
  ).then((result) => result.data);
}

export function importArticleMarkdown(params: {
  fileName?: string;
  markdown: string;
  articleTypeID?: string;
  status?: number;
}): Promise<{ id: string } | undefined> {
  return apiRequest<{ id: string }>("article/importMarkdown", {
    method: "POST",
    body: JSON.stringify({
      fileName: params.fileName,
      markdown: params.markdown,
      articleTypeID: params.articleTypeID,
      status: params.status,
    }),
  }).then((result) => result.data);
}

export function generateAiContent(params: {
  type: "summary" | "seo" | "tags";
  title?: string;
  content?: string;
}): Promise<AiGenerateResult | undefined> {
  return apiRequest<AiGenerateResult>("aiContent/generate", {
    method: "POST",
    body: JSON.stringify(params),
  }).then((result) => result.data);
}
