// 修改人：fgz
// 修改时间：2026-12-03 20:53
// 修改内容：接口地址改为从环境变量读取，便于本地/多环境切换；保留原地址作为默认值。
const normalize = (url: string): string =>
  url.endsWith("/") ? url : `${url}/`;

export const BASE_URL = normalize(
  process.env.REACT_APP_API_BASE_URL ?? "http://123.207.251.112:1000/api/"
);

export const IMG_URL = normalize(
  process.env.REACT_APP_IMG_BASE_URL ?? "http://123.207.251.112:1111/"
);

// 新增人：fgz
// 新增时间：2026-12-04 11:25
// 新增内容：图库/头像等静态资源由 API 的 wwwroot 提供，这里统一补全 API 源地址。
export const API_ORIGIN = (() => {
  try {
    return new URL(BASE_URL).origin;
  } catch {
    return "";
  }
})();

export function assetUrl(path?: string): string {
  if (!path) {
    return "";
  }
  if (/^https?:\/\//i.test(path)) {
    return path;
  }
  return `${API_ORIGIN}${path.startsWith("/") ? "" : "/"}${path}`;
}

export const RSS_URL = `${BASE_URL}site/getRss`;
export const SITEMAP_URL = `${BASE_URL}site/getSitemap`;
