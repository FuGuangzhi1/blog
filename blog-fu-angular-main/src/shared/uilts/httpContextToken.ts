import { HttpContext, HttpContextToken } from '@angular/common/http';

export const IS_LOADING = new HttpContextToken<boolean>(() => false);
export const IS_MESSAGE = new HttpContextToken<boolean>(() => false);
export const IS_ERROR = new HttpContextToken<boolean>(() => false);
export const IS_RETRY = new HttpContextToken<boolean>(() => false);
// 新增人：fgz
// 新增时间：2026-12-08 10:30
// 新增内容：页面自行展示错误时跳过拦截器的统一 toast，避免同一次失败提示两遍。
export const IS_ERROR_SILENT = new HttpContextToken<boolean>(() => false);
/**
 * HTTP request to add loading animation
 */
export const isLoading = {
  context: new HttpContext().set(IS_LOADING, true),
};
/**
 * The request message is displayed
 */
export const isMessage = {
  context: new HttpContext().set(IS_MESSAGE, true),
};
/**
 * The request error message
 */
export const isError = {
  context: new HttpContext().set(IS_ERROR, true),
};
// 新增人：fgz
// 新增时间：2026-12-08 10:30
// 新增内容：错误交给页面展示（仍抛 Error），拦截器不弹 toast。
export const isErrorSilent = {
  context: new HttpContext().set(IS_ERROR, true).set(IS_ERROR_SILENT, true),
};
/**
 * HTTP request to add loading animation and request message is displayed
 */
export const isLoadingAndMessage = {
  context: new HttpContext().set(IS_LOADING, true).set(IS_MESSAGE, true),
};
/**
 * HTTP request to add loading animation and request error message is displayed
 */
export const isLoadingAndError = {
  context: new HttpContext().set(IS_LOADING, true).set(IS_ERROR, true),
};

/**
 * HTTP request to add request  message and  error message is displayed
 */
export const isMessageAndError = {
  context: new HttpContext().set(IS_MESSAGE, true).set(IS_ERROR, true),
};
/**
 * HTTP request to  add loading animation and  request  message and  error message is displayed
 */
// 修改人：fgz
// 修改时间：2026-12-03 20:34
// 修改内容：1) 原来这里漏了 IS_LOADING，名字带 loading 却不生效；
//           2) 原来这几个导出是裸 HttpContext，调用方用 { ...isLoadingAndError } 展开得到的是内部 map 字段，
//              loading/message 全部失效；统一成 { context: ... } 结构，与 isError/isMessage 保持一致。
export const isLoadingAndMessageAndError = {
  context: new HttpContext()
    .set(IS_LOADING, true)
    .set(IS_MESSAGE, true)
    .set(IS_ERROR, true),
};
