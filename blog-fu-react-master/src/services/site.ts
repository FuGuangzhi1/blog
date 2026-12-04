import {
  Announcement,
  ArchiveItem,
  AuthorProfile,
  AuthorSummary,
  DiaryItem,
  DiaryOptions,
  PagedResult,
  PictureItem,
  SiteInfo,
  SiteStats,
} from "../types/blog";
import { apiRequest, buildQuery } from "./api";

// 新增人：fgz
// 新增时间：2026-12-04 11:25
// 新增内容：站点公开信息、日记、图库与作者接口封装。

export function getSiteInfo(): Promise<SiteInfo | undefined> {
  return apiRequest<SiteInfo>("site/getSiteInfo").then((result) => result.data);
}

export function getSiteStats(): Promise<SiteStats | undefined> {
  return apiRequest<SiteStats>("site/getSiteStats").then((result) => result.data);
}

export function getAnnouncements(): Promise<Announcement[]> {
  return apiRequest<Announcement[]>("site/getAnnouncements").then(
    (result) => result.data ?? []
  );
}

export function getDiaryList(params: {
  page: number;
  size: number;
  keyword?: string;
  mood?: string;
  weather?: string;
  year?: number;
  month?: number;
}): Promise<PagedResult<DiaryItem>> {
  return apiRequest<PagedResult<DiaryItem>>(
    `diary/getDiaryList${buildQuery(params)}`
  ).then((result) => result.data ?? { total: 0, items: [] });
}

export function getDiaryDetail(id: string): Promise<DiaryItem | undefined> {
  return apiRequest<DiaryItem>(
    `diary/getDiaryDetail${buildQuery({ id })}`
  ).then((result) => result.data);
}

export function getDiaryArchive(): Promise<ArchiveItem[]> {
  return apiRequest<ArchiveItem[]>("diary/getDiaryArchive").then(
    (result) => result.data ?? []
  );
}

export function getDiaryOptions(): Promise<DiaryOptions> {
  return apiRequest<DiaryOptions>("diary/getDiaryOptions").then(
    (result) => result.data ?? { moods: [], weathers: [] }
  );
}

export function getRandomDiary(): Promise<DiaryItem | undefined> {
  return apiRequest<DiaryItem>("diary/getRandomDiary").then(
    (result) => result.data ?? undefined
  );
}

export function getPictures(params: {
  page: number;
  size: number;
  keyword?: string;
}): Promise<PagedResult<PictureItem>> {
  return apiRequest<PagedResult<PictureItem>>(
    `picture/getPublicPictureList${buildQuery(params)}`
  ).then((result) => result.data ?? { total: 0, items: [] });
}

export function getAuthorProfile(id: string): Promise<AuthorProfile | undefined> {
  return apiRequest<AuthorProfile>(
    `author/getAuthorProfile${buildQuery({ id })}`
  ).then((result) => result.data);
}

export function getAuthorList(size = 20): Promise<AuthorSummary[]> {
  return apiRequest<AuthorSummary[]>(
    `author/getAuthorList${buildQuery({ size })}`
  ).then((result) => result.data ?? []);
}
