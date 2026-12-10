import { dictionaries } from "./dictionaries";
import {
  createContext,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";

// 新增人：fgz
// 新增时间：2026-12-04 02:00
// 新增内容：React 轻量国际化。提供中英文词典、语言持久化与 useI18n Hook，不引入额外依赖。
// 修改人：fgz
// 修改时间：2026-12-08 13:30
// 修改内容：新增 Translate 类型与无 Hook 的 translate 函数，供 services/utils 里的提示文案使用；
//           t 支持 {name}、{count} 这类占位符替换。
export type Lang = "zh" | "en" | "de" | "ja";

export type Translate = (
  key: string,
  fallback?: string,
  vars?: Record<string, string | number>
) => string;

export const DICTIONARY: Record<Lang, Record<string, string>> = dictionaries;

interface I18nValue {
  lang: Lang;
  setLang: (lang: Lang) => void;
  t: Translate;
}

const I18nContext = createContext<I18nValue | null>(null);

// 新增人：fgz
// 新增时间：2026-12-08 13:30
// 新增内容：读取持久化语言、按语言查词并替换占位符，供 Hook 与无 Hook 场景共用。
function readStoredLang(): Lang {
  if (typeof window === "undefined") {
    return "zh";
  }
  const saved = window.localStorage.getItem("lang");
  return saved === "en" || saved === "de" || saved === "ja" ? saved : "zh";
}

function lookup(lang: Lang, key: string, fallback?: string): string {
  const primary = DICTIONARY[lang][key];
  if (primary) return primary;
  const secondary = lang === "zh" ? undefined : DICTIONARY.en[key];
  return secondary ?? DICTIONARY.zh[key] ?? fallback ?? key;
}

function formatMessage(message: string, vars?: Record<string, string | number>): string {
  if (!vars) return message;
  return message.replace(/\{(\w+)\}/g, (match, name: string) =>
    vars[name] === undefined ? match : String(vars[name])
  );
}

// 新增人：fgz
// 新增时间：2026-12-08 13:30
// 新增内容：无 Hook 版本的翻译入口，services/utils 的用户提示文案可直接调用。
export function translate(
  key: string,
  fallback?: string,
  vars?: Record<string, string | number>
): string {
  return formatMessage(lookup(readStoredLang(), key, fallback), vars);
}

export function I18nProvider({ children }: { children: ReactNode }) {
  const [lang, setLangState] = useState<Lang>(readStoredLang);

  useEffect(() => {
    const htmlLang = lang === "zh" ? "zh-CN" : lang === "de" ? "de-DE" : lang === "ja" ? "ja-JP" : "en";
    document.documentElement.lang = htmlLang;
  }, [lang]);

  const value = useMemo<I18nValue>(
    () => ({
      lang,
      setLang: (next: Lang) => {
        window.localStorage.setItem("lang", next);
        setLangState(next);
      },
      t: (key: string, fallback?: string, vars?: Record<string, string | number>) =>
        formatMessage(lookup(lang, key, fallback), vars),
    }),
    [lang]
  );

  return <I18nContext.Provider value={value}>{children}</I18nContext.Provider>;
}

export function useI18n(): I18nValue {
  const value = useContext(I18nContext);
  if (!value) {
    throw new Error("useI18n must be used inside I18nProvider");
  }
  return value;
}
