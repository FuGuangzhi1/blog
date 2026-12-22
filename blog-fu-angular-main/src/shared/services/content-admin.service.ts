import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { isError } from "../utils/httpContextToken";
import { ResponseResult } from "../utils/entities";

// 新增人：fgz
// 新增时间：2026-12-11 09:20
// 新增内容：后台内容模块（文章/评论/日记/图库/回收站）的 HTTP 服务，
//           页面组件不再直接注入 HttpClient。
@Injectable({ providedIn: "root" })
export class ContentAdminService {
  private readonly http = inject(HttpClient);

  public getArticleList<T>(params: {
    page: number;
    size: number;
    keyword?: string;
    status?: number;
  }): Observable<ResponseResult<{ total: number; items: T[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: T[] }>>(
      "article/getArticleList",
      { params: { ...params }, ...isError }
    );
  }

  public getArticleTypes<T>(): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>("article/getArticleTypes", { ...isError });
  }

  public getArticleDetail<T>(id: string, increaseHeat = false): Observable<ResponseResult<T>> {
    return this.http.get<ResponseResult<T>>(
      `article/getArticleDetail?id=${id}&increaseHeat=${increaseHeat}`,
      { ...isError }
    );
  }

  public addArticle(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>("article/addArticle", body, { ...isError });
  }

  public editArticle(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>("article/editArticle", body, { ...isError });
  }

  public removeArticle(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`article/removeArticle?id=${id}`, {
      ...isError,
    });
  }

  public getCommentList<T>(params: {
    page: number;
    size: number;
    status?: number;
  }): Observable<ResponseResult<{ total: number; items: T[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: T[] }>>(
      "comment/getCommentList",
      { params: { ...params }, ...isError }
    );
  }

  public removeComment(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`comment/removeComment?id=${id}`, {
      ...isError,
    });
  }

  public getDiaryList<T>(params: {
    page: number;
    size: number;
  }): Observable<ResponseResult<{ total: number; items: T[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: T[] }>>(
      "diary/getDiaryList",
      { params: { ...params }, ...isError }
    );
  }

  public addDiary(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>("diary/addDiary", body, { ...isError });
  }

  public editDiary(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>("diary/editDiary", body, { ...isError });
  }

  public removeDiary(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`diary/removeDiary?id=${id}`, {
      ...isError,
    });
  }

  public getPictureList<T>(params: {
    page: number;
    size: number;
    keyword?: string;
  }): Observable<ResponseResult<{ total: number; items: T[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: T[] }>>(
      "picture/getPictureList",
      { params: { ...params }, ...isError }
    );
  }

  public downloadPicture(id: string): Observable<Blob> {
    return this.http.get("picture/getPictureDownload", {
      params: { id },
      responseType: "blob",
      ...isError,
    });
  }

  public removePicture(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>("picture/removePicture", {
      params: { id },
      ...isError,
    });
  }

  public getDeletedArticles<T>(params: {
    page: number;
    size: number;
  }): Observable<ResponseResult<{ total: number; items: T[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: T[] }>>(
      "article/getDeletedArticleList",
      { params: { ...params }, ...isError }
    );
  }

  public getDeletedComments<T>(params: {
    page: number;
    size: number;
  }): Observable<ResponseResult<{ total: number; items: T[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: T[] }>>(
      "comment/getDeletedCommentList",
      { params: { ...params }, ...isError }
    );
  }

  public getDeletedDiaries<T>(params: {
    page: number;
    size: number;
  }): Observable<ResponseResult<{ total: number; items: T[] }>> {
    return this.http.get<ResponseResult<{ total: number; items: T[] }>>(
      "diary/getDeletedDiaryList",
      { params: { ...params }, ...isError }
    );
  }

  public restoreArticle(id: string): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>(`article/restoreArticle?id=${id}`, null, {
      ...isError,
    });
  }

  public restoreComment(id: string): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>(`comment/restoreComment?id=${id}`, null, {
      ...isError,
    });
  }

  public restoreDiary(id: string): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>(`diary/restoreDiary?id=${id}`, null, {
      ...isError,
    });
  }

  // 新增人：fgz
  // 新增时间：2026-12-21 18:20
  // 新增内容：标签、友链、评论审核、AI 写作辅助与文章 Markdown 导入导出接口。

  public getTagList<T>(admin = false): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>(
      admin ? "tag/getAllTagList" : "tag/getTagList",
      { ...isError }
    );
  }

  public addTag(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>("tag/addTag", body, { ...isError });
  }

  public editTag(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>("tag/editTag", body, { ...isError });
  }

  public removeTag(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`tag/removeTag?id=${id}`, { ...isError });
  }

  public getFriendLinks<T>(admin = false): Observable<ResponseResult<T[]>> {
    return this.http.get<ResponseResult<T[]>>(
      admin ? "friendLink/getAllFriendLinkList" : "friendLink/getFriendLinkList",
      { ...isError }
    );
  }

  public addFriendLink(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.post<ResponseResult<boolean>>("friendLink/addFriendLink", body, { ...isError });
  }

  public editFriendLink(body: unknown): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>("friendLink/editFriendLink", body, { ...isError });
  }

  public removeFriendLink(id: string): Observable<ResponseResult<boolean>> {
    return this.http.delete<ResponseResult<boolean>>(`friendLink/removeFriendLink?id=${id}`, {
      ...isError,
    });
  }

  public approveComment(id: string): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>(`comment/approveComment?id=${id}`, null, {
      ...isError,
    });
  }

  public rejectComment(id: string): Observable<ResponseResult<boolean>> {
    return this.http.put<ResponseResult<boolean>>(`comment/rejectComment?id=${id}`, null, {
      ...isError,
    });
  }

  public generateAiContent(body: {
    type: 'summary' | 'seo' | 'tags';
    title?: string;
    content?: string;
  }): Observable<ResponseResult<{ result: string; tags?: string[] }>> {
    return this.http.post<ResponseResult<{ result: string; tags?: string[] }>>(
      "aiContent/generate",
      body,
      { ...isError }
    );
  }

  public importArticleMarkdown(body: {
    fileName?: string;
    markdown: string;
    articleTypeID?: string;
    status?: number;
  }): Observable<ResponseResult<{ id: string }>> {
    return this.http.post<ResponseResult<{ id: string }>>("article/importMarkdown", body, {
      ...isError,
    });
  }

  public exportArticleMarkdown(id: string): Observable<ResponseResult<{ fileName: string; markdown: string }>> {
    return this.http.get<ResponseResult<{ fileName: string; markdown: string }>>(
      `article/exportMarkdown?id=${id}`,
      { ...isError }
    );
  }
}
