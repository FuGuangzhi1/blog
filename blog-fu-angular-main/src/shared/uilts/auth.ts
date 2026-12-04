// 新增人：fgz
// 新增时间：2026-12-04 11:20
// 新增内容：从本地 JWT 中解析当前登录用户，供个人中心、聊天等页面展示与定位自己。
//           后端 JWT 的 User 声明是序列化后的用户对象（PascalCase），这里统一转成小写字段。
let currentAccessToken = '';

/**
 * 由 AuthService 写入当前访问令牌（只存内存，不落 localStorage）
 */
export function setAuthToken(token: string): void {
  currentAccessToken = token ?? '';
}

/**
 * 获取当前访问令牌
 */
export function getAuthToken(): string {
  return currentAccessToken;
}

export interface CurrentUser {
  id: string;
  account?: string;
  name?: string;
  nickName?: string;
  email?: string;
  avatarUrl?: string;
}

/**
 * 解析 JWT payload（base64url）
 */
function decodePayload(token: string): Record<string, any> | null {
  const payload = token.split('.')[1];
  if (!payload) {
    return null;
  }
  try {
    const normalized = payload.replace(/-/g, '+').replace(/_/g, '/');
    const padded = normalized.padEnd(normalized.length + ((4 - (normalized.length % 4)) % 4), '=');
    const binary = atob(padded);
    const bytes = Array.from(binary).map((char) => '%' + ('00' + char.charCodeAt(0).toString(16)).slice(-2));
    return JSON.parse(decodeURIComponent(bytes.join('')));
  } catch {
    return null;
  }
}

/**
 * 获取当前登录用户
 */
export function getCurrentUser(): CurrentUser | null {
  const token = getAuthToken();
  if (!token) {
    return null;
  }

  const payload = decodePayload(token);
  const raw = payload?.['User'] ?? payload?.['user'];
  if (!raw) {
    return null;
  }

  let user: any = raw;
  if (typeof raw === 'string') {
    try {
      user = JSON.parse(raw);
    } catch {
      // 修改人：fgz
      // 修改时间：2026-12-04 17:45
      // 修改内容：JWT 中的 User 声明损坏时返回 null，避免个人中心/聊天页因 JSON.parse 抛异常白屏。
      return null;
    }
  }
  const id = user?.id ?? user?.ID;
  if (!id) {
    return null;
  }

  return {
    id,
    account: user.account ?? user.Account,
    name: user.name ?? user.Name,
    nickName: user.nickName ?? user.NickName,
    email: user.email ?? user.Email,
    avatarUrl: user.avatarUrl ?? user.AvatarUrl,
  };
}

/**
 * 当前用户显示名
 */
export function currentUserDisplayName(): string {
  const user = getCurrentUser();
  return user?.nickName || user?.name || user?.account || '用户';
}
