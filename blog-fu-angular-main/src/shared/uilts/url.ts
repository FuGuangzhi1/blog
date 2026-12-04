import { environment } from 'src/environments/environment';

// 新增人：fgz
// 新增时间：2026-12-04 16:20
// 新增内容：统一处理后端返回的相对文件地址（/picture/xxx、/avatar/xxx、/video/xxx），
//           补全为当前 API 地址，兼容绝对地址与 blob/data URL。

/**
 * 解析文件可访问地址
 */
export function resolveFileUrl(url?: string | null): string {
  if (!url) {
    return '';
  }
  if (/^(https?:)?\/\//i.test(url) || url.startsWith('data:') || url.startsWith('blob:')) {
    return url;
  }
  return `${environment.imgUrl}${url.startsWith('/') ? '' : '/'}${url}`;
}

/**
 * 触发浏览器下载
 */
export function saveBlob(blob: Blob, fileName: string): void {
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement('a');
  anchor.href = url;
  anchor.download = fileName || 'download';
  document.body.appendChild(anchor);
  anchor.click();
  document.body.removeChild(anchor);
  URL.revokeObjectURL(url);
}
