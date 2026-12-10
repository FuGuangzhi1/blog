import { BASE_URL } from "../config/APIURL";
import { translate } from "../i18n/I18nContext";
import { ResponseResult } from "../types/blog";
import { clearAuth, getAccessToken, getLanguageTag, setAccessToken } from "../utils/authStorage";

// 新增人：fgz
// 新增时间：2026-12-04 10:20
// 新增内容：统一的 fetch 请求层。自动携带 AccessToken / RefreshToken，后端续期时回写新的 token，
//           401 统一清理登录态并通知外层跳转登录页。
// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：网络、登录过期、验证码与请求失败提示改用 i18n 文案，随当前语言展示。

export class ApiError extends Error {
  status: number;

  constructor(message: string, status: number) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

let unauthorizedHandler: (() => void) | null = null;

export function setUnauthorizedHandler(handler: (() => void) | null): void {
  unauthorizedHandler = handler;
}

export function buildQuery(params: Record<string, string | number | boolean | undefined | null>): string {
  const search = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== "") {
      search.append(key, String(value));
    }
  });
  const query = search.toString();
  return query ? `?${query}` : "";
}

let refreshTask: Promise<string> | null = null;

// 新增人：fgz 新增时间：2026-12-04 22:25
// 新增内容：使用 HttpOnly Cookie 刷新访问令牌，并发请求共享同一个刷新任务。
export async function refreshAccessToken(): Promise<string> {
  if (!refreshTask) {
    refreshTask = fetch(`${BASE_URL}account/refreshToken`, {
      method: "POST",
      credentials: "include",
      headers: { language: getLanguageTag() },
    })
      .then(async (response) => {
        if (!response.ok) {
          throw new ApiError(translate("error.sessionExpired"), 401);
        }
        const body = (await response.json()) as ResponseResult<{ accessToken: string }>;
        const token = body.data?.accessToken ?? "";
        if (!token) {
          throw new ApiError(translate("error.sessionExpired"), 401);
        }
        setAccessToken(token);
        return token;
      })
      .finally(() => {
        refreshTask = null;
      });
  }
  return refreshTask;
}

export async function refreshSession(): Promise<boolean> {
  try {
    await refreshAccessToken();
    return true;
  } catch {
    return false;
  }
}

export async function apiRequest<T>(
  path: string,
  options: RequestInit = {}
): Promise<ResponseResult<T>> {
  const headers = new Headers(options.headers);
  headers.set("language", getLanguageTag());
  const accessToken = getAccessToken();
  if (accessToken) {
    headers.set("AccessToken", accessToken);
  }
  if (options.body && !(options.body instanceof FormData) && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  const requestUrl = `${BASE_URL}${path.replace(/^\//, "")}`;
  // 修改人：fgz
  // 修改时间：2026-12-10 17:35
  // 修改内容：跨域开发环境也要携带刷新 Cookie；登录/刷新/登出等 account 接口不再触发 401 重试，
  //           避免密码错误时被当成会话过期并清空已有登录态。
  const doFetch = () => fetch(requestUrl, { ...options, headers, credentials: "include" });
  const isAccountEndpoint = path.replace(/^\//, "").startsWith("account/");

  let response: Response;
  try {
    response = await doFetch();
    if (response.status === 401 && !isAccountEndpoint) {
      // 修改人：fgz 修改时间：2026-12-04 22:28
      // 修改内容：访问令牌过期时用 Cookie 刷新一次并重试，失败再由统一 401 逻辑清理登录态。
      try {
        const renewed = await refreshAccessToken();
        headers.set("AccessToken", renewed);
        response = await doFetch();
      } catch (refreshError) {
        // 修改人：fgz
        // 修改时间：2026-12-04 17:45
        // 修改内容：刷新失败时在抛错前清理本地登录态并通知页面。原来直接跳出，
        //           跳过了下面的 401 清理逻辑，界面会继续显示已登录。
        clearAuth();
        unauthorizedHandler?.();
        throw refreshError;
      }
    }
  } catch (error) {
    if (error instanceof ApiError) {
      throw error;
    }
    // 新增人：fgz 新增时间：2026-12-05 16:50 新增内容：主动取消的请求原样抛出 AbortError，调用方可静默忽略。
    if (error instanceof DOMException && error.name === "AbortError") {
      throw error;
    }
    throw new ApiError(translate("error.network"), 0);
  }

  // 后端用 RefreshToken 续期时会把新的 AccessToken 放在响应头里
  const renewedToken = response.headers.get("AccessToken");
  if (renewedToken) {
    setAccessToken(renewedToken);
  }

  if (response.status === 401) {
    clearAuth();
    unauthorizedHandler?.();
    throw new ApiError(translate("error.sessionExpired"), 401);
  }

  const contentType = response.headers.get("Content-Type") ?? "";
  let body: ResponseResult<T> | null = null;
  if (contentType.includes("application/json")) {
    body = (await response.json().catch(() => null)) as ResponseResult<T> | null;
  }

  if (!response.ok) {
    throw new ApiError(
      body?.message ?? translate("error.requestFailed", undefined, { status: response.status }),
      response.status
    );
  }

  return body ?? {};
}

/**
 * 获取图形验证码，codeKey 由后端放在响应头里
 */
export async function getCaptchaImage(): Promise<{ imageUrl: string; codeKey: string }> {
  let response: Response;
  try {
    response = await fetch(`${BASE_URL}account/getVerificationCodeV2?type=1`, {
      cache: "no-store",
    });
  } catch {
    throw new ApiError(translate("error.captchaLoad"), 0);
  }
  if (!response.ok) {
    throw new ApiError(translate("error.captchaLoadShort"), response.status);
  }
  const codeKey = response.headers.get("codeKey") ?? "";
  const blob = await response.blob();
  return { imageUrl: URL.createObjectURL(blob), codeKey };
}
