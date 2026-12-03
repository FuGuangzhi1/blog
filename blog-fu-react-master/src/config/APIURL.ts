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
