import { BASE_URL } from "../config/APIURL";
import { translate } from "../i18n/I18nContext";
import { getAccessToken, getLanguageTag } from "./authStorage";
import { refreshAccessToken, ApiError } from "../services/api";

// 新增人：fgz
// 新增时间：2026-12-10 18:20
// 新增内容：统一的文件上传封装（XHR，支持上传进度、取消与 401 续期重试），
//           替代 React 中只为 Eggs 页面存在的 @ngify/http + RxJS 传输层。

export interface UploadOptions {
  onProgress?: (percent: number) => void;
  signal?: AbortSignal;
}

function parseErrorMessage(blob: Blob, fallback: string): Promise<string> {
  return blob
    .text()
    .then((text) => {
      try {
        const parsed = JSON.parse(text) as { message?: string };
        return parsed.message ?? fallback;
      } catch {
        return text ? text.slice(0, 200) : fallback;
      }
    })
    .catch(() => fallback);
}

function sendOnce(url: string, formData: FormData, options: UploadOptions): Promise<Blob> {
  return new Promise<Blob>((resolve, reject) => {
    const xhr = new XMLHttpRequest();
    xhr.open("POST", url, true);
    xhr.responseType = "blob";
    xhr.setRequestHeader("language", getLanguageTag());
    const token = getAccessToken();
    if (token) {
      xhr.setRequestHeader("AccessToken", token);
    }

    const onAbort = (): void => xhr.abort();
    options.signal?.addEventListener("abort", onAbort, { once: true });

    xhr.upload.onprogress = (event) => {
      if (event.lengthComputable && options.onProgress) {
        options.onProgress(Math.min(99, Math.round((event.loaded / event.total) * 100)));
      }
    };

    xhr.onload = () => {
      options.signal?.removeEventListener("abort", onAbort);
      if (xhr.status >= 200 && xhr.status < 300) {
        options.onProgress?.(100);
        resolve(xhr.response as Blob);
        return;
      }

      const blob = xhr.response as Blob;
      void parseErrorMessage(blob, translate("eggs.processFailed")).then((message) => {
        reject(new ApiError(message, xhr.status));
      });
    };

    xhr.onerror = () => {
      options.signal?.removeEventListener("abort", onAbort);
      reject(new Error(translate("error.network")));
    };

    xhr.onabort = () => {
      options.signal?.removeEventListener("abort", onAbort);
      reject(new DOMException("Upload aborted", "AbortError"));
    };

    xhr.send(formData);
  });
}

export async function uploadFile(
  path: string,
  formData: FormData,
  options: UploadOptions = {}
): Promise<Blob> {
  const url = `${BASE_URL}${path.replace(/^\//, "")}`;
  try {
    return await sendOnce(url, formData, options);
  } catch (error) {
    if (error instanceof DOMException && error.name === "AbortError") {
      throw error;
    }
    if (!(error instanceof ApiError) || error.status !== 401) {
      throw error;
    }
    // 访问令牌过期时刷新一次并重试；刷新失败由 api.ts 清理登录态。
    await refreshAccessToken();
    return sendOnce(url, formData, options);
  }
}
