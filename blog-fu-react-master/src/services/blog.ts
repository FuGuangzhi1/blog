import {
  ArchiveItem,
  ArticleDetail,
  ArticleItem,
  ArticleSaveParams,
  ArticleType,
  CommentItem,
  PagedResult,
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
  year?: number;
  month?: number;
  authorId?: string;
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

export function addArticle(params: ArticleSaveParams): Promise<{ id: string } | undefined> {
  return apiRequest<{ id: string }>("article/addArticle", {
    method: "POST",
    body: JSON.stringify({
      title: params.title,
      coverImg: params.coverImg,
      content: params.content,
      articleTypeID: params.articleTypeID,
    }),
  }).then((result) => result.data);
}

export function editArticle(params: ArticleSaveParams): Promise<{ id: string } | undefined> {
  return apiRequest<{ id: string }>("article/editArticle", {
    method: "PUT",
    body: JSON.stringify({
      id: params.id,
      title: params.title,
      coverImg: params.coverImg,
      content: params.content,
      articleTypeID: params.articleTypeID,
    }),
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

export function addComment(articleId: string, content: string): Promise<unknown> {
  return apiRequest("comment/addComment", {
    method: "POST",
    body: JSON.stringify({ articleID: articleId, commentContent: content }),
  });
}

export function removeComment(id: string): Promise<unknown> {
  return apiRequest(`comment/removeComment${buildQuery({ id })}`, {
    method: "DELETE",
  });
}
