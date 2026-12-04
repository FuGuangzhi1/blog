// 新增人：fgz
// 新增时间：2026-12-04 10:20
// 新增内容：前后端交互用到的类型定义（登录、文章、评论、分页）。

export interface ResponseResult<T> {
  message?: string;
  data?: T;
  total?: number;
}

export interface TokenResult {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  longExpiresIn: number;
}

/**
 * 从 JWT 的 User Claim 解析出来的用户信息（后端为 PascalCase）
 */
export interface UserInfo {
  ID?: string;
  Account?: string;
  Name?: string;
  NickName?: string;
  Email?: string;
  AvatarUrl?: string;
  UserAvatar?: string;
  GitHub?: string;
}

export interface AuthUser {
  id: string;
  account: string;
  name: string;
  nickName: string;
  email: string;
  avatarUrl: string;
}

export interface ArticleType {
  id: string;
  name: string;
}

export interface ArticleItem {
  id: string;
  title?: string;
  coverImg?: string;
  heat: number;
  summary?: string;
  author?: string;
  articleTypeID?: string;
  articleTypeName?: string;
  createTime?: string;
}

export interface ArticleDetail extends ArticleItem {
  content?: string;
  commentCount?: number;
}

export interface PagedResult<T> {
  total: number;
  items: T[];
}

export interface ArticleSaveParams {
  id?: string;
  title: string;
  coverImg?: string;
  content?: string;
  articleTypeID: string;
}

export interface CommentItem {
  id: string;
  commentContent?: string;
  userID?: string;
  authorName?: string;
  level?: number;
  articleID?: string;
  articleTitle?: string;
  parentCommentID?: string;
  isAnonymity?: boolean;
  createTime?: string;
}

// 新增人：fgz
// 新增时间：2026-12-04 11:25
// 新增内容：日记、归档、图库、站点信息与作者相关类型。

export interface ArchiveItem {
  year: number;
  month: number;
  count: number;
}

export interface DiaryItem {
  id: string;
  title?: string;
  weather?: string;
  mood?: string;
  content?: string;
  createTime?: string;
}

export interface DiaryOptions {
  moods: string[];
  weathers: string[];
}

export interface PictureItem {
  id: string;
  fileName?: string;
  url?: string;
  createTime?: string;
}

export interface SiteCategory {
  id: string;
  name: string;
  count: number;
}

export interface Announcement {
  id: string;
  content: string;
  sort: number;
  createTime: string;
}

export interface SiteStats {
  articleCount: number;
  commentCount: number;
  diaryCount: number;
  pictureCount: number;
  userCount: number;
  categoryCount: number;
  totalHeat: number;
  lastArticleTime?: string;
  lastCommentTime?: string;
  lastDiaryTime?: string;
}

export interface SiteInfo {
  name: string;
  description: string;
  keywords: string;
  authorName: string;
  authorBio: string;
  authorAvatar: string;
  authorGithub: string;
  location: string;
  since: string;
  icp: string;
  baseUrl: string;
  articleCount: number;
  commentCount: number;
  diaryCount: number;
  pictureCount: number;
  userCount: number;
  totalHeat: number;
  categories: SiteCategory[];
  announcements: Announcement[];
}

export interface AuthorProfile {
  id: string;
  account?: string;
  name?: string;
  nickName?: string;
  avatarUrl?: string;
  gitHub?: string;
  hobby?: string;
  createTime?: string;
  articleCount: number;
  followerCount: number;
  followingCount: number;
}

export interface AuthorSummary {
  id: string;
  name?: string;
  nickName?: string;
  avatarUrl?: string;
  articleCount: number;
}
