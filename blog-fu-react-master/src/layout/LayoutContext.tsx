import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";
import { ConfigProvider } from "antd";

// 新增人：fgz
// 新增时间：2026-12-04 11:18
// 新增内容：可配置布局系统。支持三种导航布局、内容宽度、导航风格、圆角与密度，
//           配置持久化到 localStorage，并通过 html[data-*] 驱动全局样式。

export type NavMode = "top" | "side" | "mix";
export type ContentWidth = "fixed" | "fluid";
export type NavStyle = "glass" | "gradient" | "solid";
export type RadiusSize = "small" | "medium" | "large";
export type Density = "comfortable" | "compact";

export interface LayoutConfig {
  navMode: NavMode;
  contentWidth: ContentWidth;
  navStyle: NavStyle;
  radius: RadiusSize;
  density: Density;
}

export const DEFAULT_LAYOUT: LayoutConfig = {
  navMode: "top",
  contentWidth: "fixed",
  navStyle: "glass",
  radius: "large",
  density: "comfortable",
};

const STORAGE_KEY = "layoutConfig";

const NAV_MODES: NavMode[] = ["top", "side", "mix"];
const CONTENT_WIDTHS: ContentWidth[] = ["fixed", "fluid"];
const NAV_STYLES: NavStyle[] = ["glass", "gradient", "solid"];
const RADII: RadiusSize[] = ["small", "medium", "large"];
const DENSITIES: Density[] = ["comfortable", "compact"];

const RADIUS_TOKEN: Record<RadiusSize, number> = {
  small: 8,
  medium: 14,
  large: 20,
};

interface LayoutContextValue {
  layout: LayoutConfig;
  setLayout: (patch: Partial<LayoutConfig>) => void;
  resetLayout: () => void;
  settingsOpen: boolean;
  openSettings: () => void;
  closeSettings: () => void;
}

const LayoutContext = createContext<LayoutContextValue | null>(null);

function pick<T extends string>(value: unknown, allowed: readonly T[], fallback: T): T {
  return typeof value === "string" && (allowed as readonly string[]).includes(value)
    ? (value as T)
    : fallback;
}

function readLayout(): LayoutConfig {
  try {
    const raw = window.localStorage.getItem(STORAGE_KEY);
    if (!raw) {
      return DEFAULT_LAYOUT;
    }
    const parsed = JSON.parse(raw) as Partial<LayoutConfig>;
    return {
      navMode: pick(parsed.navMode, NAV_MODES, DEFAULT_LAYOUT.navMode),
      contentWidth: pick(parsed.contentWidth, CONTENT_WIDTHS, DEFAULT_LAYOUT.contentWidth),
      navStyle: pick(parsed.navStyle, NAV_STYLES, DEFAULT_LAYOUT.navStyle),
      radius: pick(parsed.radius, RADII, DEFAULT_LAYOUT.radius),
      density: pick(parsed.density, DENSITIES, DEFAULT_LAYOUT.density),
    };
  } catch {
    return DEFAULT_LAYOUT;
  }
}

export function LayoutProvider({ children }: { children: ReactNode }) {
  const [layout, setLayoutState] = useState<LayoutConfig>(readLayout);
  const [settingsOpen, setSettingsOpen] = useState(false);

  useEffect(() => {
    const root = document.documentElement;
    root.dataset.navMode = layout.navMode;
    root.dataset.contentWidth = layout.contentWidth;
    root.dataset.navStyle = layout.navStyle;
    root.dataset.radius = layout.radius;
    root.dataset.density = layout.density;
  }, [layout]);

  const setLayout = useCallback((patch: Partial<LayoutConfig>): void => {
    setLayoutState((previous) => {
      const next = { ...previous, ...patch };
      window.localStorage.setItem(STORAGE_KEY, JSON.stringify(next));
      return next;
    });
  }, []);

  const resetLayout = useCallback((): void => {
    window.localStorage.removeItem(STORAGE_KEY);
    setLayoutState(DEFAULT_LAYOUT);
  }, []);

  const openSettings = useCallback((): void => setSettingsOpen(true), []);
  const closeSettings = useCallback((): void => setSettingsOpen(false), []);

  const value = useMemo<LayoutContextValue>(
    () => ({
      layout,
      setLayout,
      resetLayout,
      settingsOpen,
      openSettings,
      closeSettings,
    }),
    [layout, setLayout, resetLayout, settingsOpen, openSettings, closeSettings]
  );

  return (
    <LayoutContext.Provider value={value}>
      <ConfigProvider
        componentSize={layout.density === "compact" ? "small" : "middle"}
        theme={{ token: { borderRadius: RADIUS_TOKEN[layout.radius] } }}
      >
        {children}
      </ConfigProvider>
    </LayoutContext.Provider>
  );
}

export function useLayoutConfig(): LayoutContextValue {
  const value = useContext(LayoutContext);
  if (!value) {
    throw new Error("useLayoutConfig must be used inside LayoutProvider");
  }
  return value;
}
