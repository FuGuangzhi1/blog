import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";
import { ConfigProvider, theme as antdTheme } from "antd";

// 新增人：fgz
// 新增时间：2026-12-04 10:52
// 新增内容：全站主题系统。支持浅色 / 深色 / 跟随系统与主题色切换，
//           通过 antd ConfigProvider + CSS 变量同时作用于组件库和自定义样式。

export type ThemeMode = "light" | "dark" | "system";
export type ResolvedThemeMode = "light" | "dark";

export interface ThemeColor {
  name: string;
  value: string;
}

export const DEFAULT_PRIMARY_COLOR = "#6366f1";

export const THEME_COLORS: ThemeColor[] = [
  { name: "Indigo", value: "#6366f1" },
  { name: "Blue", value: "#1677ff" },
  { name: "Teal", value: "#0d9488" },
  { name: "Green", value: "#16a34a" },
  { name: "Orange", value: "#ea580c" },
  { name: "Rose", value: "#e11d48" },
  { name: "Violet", value: "#7c3aed" },
];

const MODE_STORAGE_KEY = "themeMode";
const COLOR_STORAGE_KEY = "themeColor";
const DARK_QUERY = "(prefers-color-scheme: dark)";

interface ThemeContextValue {
  mode: ThemeMode;
  resolvedMode: ResolvedThemeMode;
  primaryColor: string;
  setMode: (mode: ThemeMode) => void;
  setPrimaryColor: (color: string) => void;
  resetTheme: () => void;
}

const ThemeContext = createContext<ThemeContextValue | null>(null);

function readStoredMode(): ThemeMode {
  const stored = window.localStorage.getItem(MODE_STORAGE_KEY);
  return stored === "dark" || stored === "system" || stored === "light" ? stored : "light";
}

function readStoredColor(): string {
  return window.localStorage.getItem(COLOR_STORAGE_KEY) || DEFAULT_PRIMARY_COLOR;
}

function getSystemMode(): ResolvedThemeMode {
  return window.matchMedia && window.matchMedia(DARK_QUERY).matches ? "dark" : "light";
}

export function ThemeProvider({ children }: { children: ReactNode }) {
  const [mode, setModeState] = useState<ThemeMode>(readStoredMode);
  const [primaryColor, setPrimaryColorState] = useState<string>(readStoredColor);
  const [systemMode, setSystemMode] = useState<ResolvedThemeMode>(getSystemMode);

  useEffect(() => {
    const media = window.matchMedia?.(DARK_QUERY);
    if (!media) {
      return;
    }
    const handler = (event: MediaQueryListEvent): void => {
      setSystemMode(event.matches ? "dark" : "light");
    };
    media.addEventListener?.("change", handler);
    return () => media.removeEventListener?.("change", handler);
  }, []);

  const resolvedMode: ResolvedThemeMode = mode === "system" ? systemMode : mode;

  useEffect(() => {
    const root = document.documentElement;
    root.dataset.theme = resolvedMode;
    root.style.colorScheme = resolvedMode;
    root.style.setProperty("--theme-primary", primaryColor);
  }, [resolvedMode, primaryColor]);

  const setMode = useCallback((next: ThemeMode): void => {
    window.localStorage.setItem(MODE_STORAGE_KEY, next);
    setModeState(next);
  }, []);

  const setPrimaryColor = useCallback((color: string): void => {
    window.localStorage.setItem(COLOR_STORAGE_KEY, color);
    setPrimaryColorState(color);
  }, []);

  const resetTheme = useCallback((): void => {
    window.localStorage.removeItem(MODE_STORAGE_KEY);
    window.localStorage.removeItem(COLOR_STORAGE_KEY);
    setModeState("light");
    setPrimaryColorState(DEFAULT_PRIMARY_COLOR);
  }, []);

  const value = useMemo<ThemeContextValue>(
    () => ({
      mode,
      resolvedMode,
      primaryColor,
      setMode,
      setPrimaryColor,
      resetTheme,
    }),
    [mode, resolvedMode, primaryColor, setMode, setPrimaryColor, resetTheme]
  );

  return (
    <ThemeContext.Provider value={value}>
      <ConfigProvider
        theme={{
          algorithm: resolvedMode === "dark" ? antdTheme.darkAlgorithm : antdTheme.defaultAlgorithm,
          token: {
            colorPrimary: primaryColor,
            colorLink: primaryColor,
            borderRadius: 8,
          },
        }}
      >
        {children}
      </ConfigProvider>
    </ThemeContext.Provider>
  );
}

export function useTheme(): ThemeContextValue {
  const value = useContext(ThemeContext);
  if (!value) {
    throw new Error("useTheme must be used inside ThemeProvider");
  }
  return value;
}
