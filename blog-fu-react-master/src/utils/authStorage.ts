import { AuthUser, TokenResult, UserInfo } from "../types/blog";

// 新增人：fgz
// 新增时间：2026-12-04 10:20
// 新增内容：登录态存储与 JWT 解析。只持久化 token / refreshToken / 用户展示信息，不保存密码。

const TOKEN_KEY = "token";
const REFRESH_TOKEN_KEY = "refreshToken";
const USER_KEY = "authUser";
const REMEMBER_ACCOUNT_KEY = "rememberAccount";

// 修改人：fgz 修改时间：2026-12-04 22:20
// 修改内容：访问令牌只保存在内存；刷新令牌由后端 HttpOnly Cookie 保存，不再写 localStorage。
let accessToken = "";

export function getAccessToken(): string {
  return accessToken;
}

export function setAccessToken(token: string): void {
  accessToken = token ?? "";
}

export function getStoredUser(): AuthUser | null {
  try {
    const raw = window.localStorage.getItem(USER_KEY);
    return raw ? (JSON.parse(raw) as AuthUser) : null;
  } catch {
    return null;
  }
}

export function saveAuth(tokens: TokenResult): AuthUser | null {
  setAccessToken(tokens.accessToken);
  window.localStorage.removeItem(TOKEN_KEY);
  window.localStorage.removeItem(REFRESH_TOKEN_KEY);
  const user = parseUserFromToken(tokens.accessToken);
  if (user) {
    window.localStorage.setItem(USER_KEY, JSON.stringify(user));
  } else {
    window.localStorage.removeItem(USER_KEY);
  }
  return user;
}

export function clearAuth(): void {
  accessToken = "";
  window.localStorage.removeItem(TOKEN_KEY);
  window.localStorage.removeItem(REFRESH_TOKEN_KEY);
  window.localStorage.removeItem(USER_KEY);
}

export function getRememberedAccount(): string {
  return window.localStorage.getItem(REMEMBER_ACCOUNT_KEY) ?? "";
}

export function setRememberedAccount(account: string): void {
  if (account) {
    window.localStorage.setItem(REMEMBER_ACCOUNT_KEY, account);
  } else {
    window.localStorage.removeItem(REMEMBER_ACCOUNT_KEY);
  }
}

function decodePayload(token: string): Record<string, unknown> | null {
  try {
    const payloadPart = token.split(".")[1];
    if (!payloadPart) {
      return null;
    }
    const base64 = payloadPart.replace(/-/g, "+").replace(/_/g, "/");
    const padded = base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), "=");
    const bytes = Uint8Array.from(window.atob(padded), (char) => char.charCodeAt(0));
    return JSON.parse(new TextDecoder().decode(bytes)) as Record<string, unknown>;
  } catch {
    return null;
  }
}

/**
 * 判断 JWT 是否尚未过期（未携带 exp 时按有效处理）
 */
export function isTokenUsable(token: string): boolean {
  const payload = decodePayload(token);
  if (!payload) {
    return false;
  }
  const exp = typeof payload.exp === "number" ? payload.exp : 0;
  return exp === 0 || exp * 1000 > Date.now();
}

/**
 * 解析 JWT payload（base64url），取出后端写入的用户信息
 */
export function parseUserFromToken(token: string): AuthUser | null {
  try {
    const payload = decodePayload(token);
    if (!payload) {
      return null;
    }

    // 新增人：fgz
    // 新增时间：2026-12-07 14:40
    // 新增内容：优先读取标准 claim（sub/unique_name/name），旧 User JSON claim 仅用于兼容存量 token。
    const subject = payload.sub;
    if (typeof subject === "string" && subject) {
      return {
        id: subject,
        account: typeof payload.unique_name === "string" ? payload.unique_name : "",
        name: typeof payload.name === "string" ? payload.name : "",
        nickName: typeof payload.name === "string" ? payload.name : "",
        email: typeof payload.email === "string" ? payload.email : "",
        avatarUrl: typeof payload.avatarUrl === "string" ? payload.avatarUrl : "",
      };
    }

    const claim = payload.User ?? payload.user;
    const raw = typeof claim === "string" ? (JSON.parse(claim) as UserInfo) : (claim as UserInfo | undefined);
    if (!raw) {
      return null;
    }
    return {
      id: raw.ID ?? "",
      account: raw.Account ?? "",
      name: raw.Name ?? "",
      nickName: raw.NickName ?? raw.Name ?? "",
      email: raw.Email ?? "",
      avatarUrl: raw.AvatarUrl ?? raw.UserAvatar ?? "",
    };
  } catch {
    return null;
  }
}


// 新增人：fgz
// 新增时间：2026-12-08 10:50
// 新增内容：后端按 language 头返回本地化提示；前端统一从 localStorage.lang 生成标签。
export function getLanguageTag(): string {
  const lang = window.localStorage.getItem("lang");
  if (lang === "de") return "de-DE";
  if (lang === "ja") return "ja-JP";
  if (lang === "en") return "en";
  return "zh-CN";
}
