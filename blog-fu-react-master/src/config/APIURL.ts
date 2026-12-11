// 修改人：fgz
// 修改时间：2026-12-03 20:53
// 修改内容：接口地址改为从环境变量读取，便于本地/多环境切换；保留原地址作为默认值。
// 修改人：fgz
// 修改时间：2026-12-04 17:45
// 修改内容：删除硬编码的公网 HTTP 地址。生产默认走同源 /api/（由 Nginx/IIS 反向代理），
//           本地开发通过 .env.local 覆盖；避免 AccessToken/Cookie 走明文 HTTP。
const normalize = (url: string): string =>
  url.endsWith("/") ? url : `${url}/`;

// 修改人：fgz
// 修改时间：2026-12-05 16:20
// 修改内容：CRA 的 process.env.REACT_APP_* 改为 Vite 的 import.meta.env.VITE_*；
//           默认仍为同源 /api/，生产部署方式不变。
export const BASE_URL = normalize(
  import.meta.env.VITE_API_BASE_URL ?? "/api/v1/"
);

export const IMG_URL = normalize(
  import.meta.env.VITE_IMG_BASE_URL ?? "/"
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
