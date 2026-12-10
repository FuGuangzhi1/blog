// platformId = inject(PLATFORM_ID)
// if (isPlatformBrowser(this.platformId)) { 
//   // 我在浏览器里
// }
//  doc = inject(DOCUMENT)，  win = doc.defaultView

const localStorage: Storage = window.localStorage

/**
 * localStorage 设置
 * @param {String} key 键
 * @param {String} val 值
 */
export function set(key: string, val: string): void {
  try {
    if (!key) return
    return localStorage.setItem(key, val)
  } catch { }
}

/**
 * localStorage 获取
 * @param {String} key 键
 * @return {Boolean} key 对应 localStorage 的值
 */
export function get(key: string): string {
  try {
    if (!key) return ''
    return localStorage.getItem(key) ?? ''
  } catch {
    return ''
  }
}

// 新增人：fgz
// 新增时间：2026-12-05 15:58
// 新增内容：localStorage JSON 安全解析。损坏的 JSON、null 或不符合校验器的数据统一返回 null，
//           避免布局初始化等关键路径因脏缓存直接抛错。
/**
 * 安全解析 localStorage 中的 JSON
 * @param {String} raw 原始字符串
 * @param {Function} validator 可选类型/结构校验器
 * @return {T | null} 解析结果，失败返回 null
 */
export function safeJsonParse<T>(
  raw: string,
  validator?: (value: unknown) => value is T
): T | null {
  if (!raw) return null
  try {
    const parsed: unknown = JSON.parse(raw)
    if (validator && !validator(parsed)) return null
    return parsed as T
  } catch {
    return null
  }
}

/**
 * 清除 localStorage，若不填参数 key ，则清除所有 localStorage
 * @param {String} key 键
 * @return {Boolean} 是否清除成功
 */
export function remove(key: string): boolean | void {
  try {
    if (typeof key === 'undefined') return localStorage.clear()
    return localStorage.removeItem(key)
  } catch {
    return false
  }
}

/**
 * 检查是否支持 localStorage
 * @return {Boolean} 当前浏览器是否支持 localStorage
 */
export function support(): boolean {
  try {
    localStorage.setItem('key', 'value')
    if (localStorage.getItem('key') === 'value') {
      localStorage.removeItem('key')
      return true
    } else {
      return false
    }
  } catch {
    return false
  }
}

// 默认导出全量方法
export default {
  get,
  set,
  remove,
  support,
  safeJsonParse
}
