// 修改人：fgz
// 修改时间：2026-12-04 17:45
// 修改内容：删除硬编码的公网 HTTP 地址。生产默认走同源 /api/，由 Nginx/IIS 反向代理到 API，
//           避免 AccessToken 与刷新 Cookie 通过明文 HTTP 传输；图片同样走同源。
export const environment = {
  production: true,
  baseURL: '/api/v1/',
  imgUrl: '',
};
