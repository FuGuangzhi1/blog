import { Injectable, signal } from "@angular/core";
import { dictionaries } from "./dictionaries";

// 新增人：fgz
// 新增时间：2026-12-04 01:20
// 新增内容：轻量前端国际化服务，内置中文/英文词典，语言选择保存在 localStorage。
//           不引入额外依赖，模板通过 t 管道、TS 通过 i18n.t() 使用。
export type Lang = 'zh' | 'en' | 'de' | 'ja';

// 修改人：fgz 修改时间：2026-12-08 13:30
// 修改内容：导出 DICTIONARY 供单测校验键覆盖；de/ja 补齐到与 zh 相同的键集合。
export const DICTIONARY: Record<Lang, Record<string, string>> = dictionaries;

@Injectable({ providedIn: 'root' })
export class I18nService {
  public readonly lang = signal<Lang>(this.read());

  // 新增人：fgz
  // 新增时间：2026-12-05 16:10
  // 新增内容：翻译管道是 impure 的，模板约 189 处 | t 会在每轮变更检测时重复查字典；
  //           这里按 lang+key+fallback 缓存结果，字典是静态的，缓存有界且无需手动失效。
  private readonly translateCache = new Map<string, string>();

  public constructor() {
    this.apply(this.lang());
  }

  public t(key: string, fallback?: string): string {
    const current = this.lang();
    const cacheKey = `${current}|${key}|${fallback ?? ''}`;
    const cached = this.translateCache.get(cacheKey);
    if (cached !== undefined) {
      return cached;
    }

    const value = DICTIONARY[current][key] ?? (current === 'zh' ? undefined : DICTIONARY.en[key]) ?? DICTIONARY.zh[key] ?? fallback ?? key;
    this.translateCache.set(cacheKey, value);
    return value;
  }

  public setLang(lang: Lang): void {
    this.lang.set(lang);
    window.localStorage.setItem('lang', lang);
    this.apply(lang);
  }

  private read(): Lang {
    const saved = window.localStorage.getItem('lang') as Lang | null;
    return saved === 'en' || saved === 'de' || saved === 'ja' ? saved : 'zh';
  }

  private apply(lang: Lang): void {
    document.documentElement.lang = lang === 'zh' ? 'zh-CN' : lang === 'de' ? 'de-DE' : lang === 'ja' ? 'ja-JP' : 'en';
  }
}
