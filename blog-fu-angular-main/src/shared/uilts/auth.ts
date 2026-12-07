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
// 修改人：fgz
// 修改时间：2026-12-05 17:51
// 修改内容：payload 与 User 声明改为 unknown/Record 类型，读取字段时统一走字符串收窄，去掉 any。
function decodePayload(token: string): Record<string, unknown> | null {
  const payload = token.split('.')[1];
  if (!payload) {
    return null;
  }
  try {
    const normalized = payload.replace(/-/g, '+').replace(/_/g, '/');
    const padded = normalized.padEnd(normalized.length + ((4 - (normalized.length % 4)) % 4), '=');
    const binary = atob(padded);
    const bytes = Array.from(binary).map((char) => '%' + ('00' + char.charCodeAt(0).toString(16)).slice(-2));
    const parsed: unknown = JSON.parse(decodeURIComponent(bytes.join('')));
    return typeof parsed === 'object' && parsed !== null ? (parsed as Record<string, unknown>) : null;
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
  if (!payload) {
    return null;
  }

  // 新增人：fgz
  // 新增时间：2026-12-07 14:42
  // 新增内容：优先读取标准 claim（sub/unique_name/name），旧 User JSON claim 仅用于兼容存量 token。
  const subject = asString(payload['sub']);
  if (subject) {
    return {
      id: subject,
      account: asString(payload['unique_name']),
      name: asString(payload['name']),
      nickName: asString(payload['name']),
      email: asString(payload['email']),
      avatarUrl: asString(payload['avatarUrl']),
    };
  }

  const raw = payload['User'] ?? payload['user'];
  if (!raw) {
    return null;
  }

  let user: Record<string, unknown> | null = null;
  if (typeof raw === 'string') {
    try {
      const parsed: unknown = JSON.parse(raw);
      user = typeof parsed === 'object' && parsed !== null ? (parsed as Record<string, unknown>) : null;
    } catch {
      // 修改人：fgz
      // 修改时间：2026-12-04 17:45
      // 修改内容：JWT 中的 User 声明损坏时返回 null，避免个人中心/聊天页因 JSON.parse 抛异常白屏。
      return null;
    }
  } else if (typeof raw === 'object') {
    user = raw as Record<string, unknown>;
  }
  if (!user) {
    return null;
  }
  const id = asString(user['id']) ?? asString(user['ID']);
  if (!id) {
    return null;
  }

  return {
    id,
    account: asString(user['account']) ?? asString(user['Account']),
    name: asString(user['name']) ?? asString(user['Name']),
    nickName: asString(user['nickName']) ?? asString(user['NickName']),
    email: asString(user['email']) ?? asString(user['Email']),
    avatarUrl: asString(user['avatarUrl']) ?? asString(user['AvatarUrl']),
  };
}

/**
 * 只接受字符串，其他类型统一返回 undefined
 */
function asString(value: unknown): string | undefined {
  return typeof value === 'string' ? value : undefined;
}

/**
 * 当前用户显示名
 */
export function currentUserDisplayName(): string {
  const user = getCurrentUser();
  return user?.nickName || user?.name || user?.account || '用户';
}
