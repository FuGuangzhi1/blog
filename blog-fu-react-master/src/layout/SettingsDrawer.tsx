import { Button, Drawer, Segmented } from "antd";
import {
  AppstoreOutlined,
  BgColorsOutlined,
  BorderOutlined,
  CheckCircleFilled,
  CheckOutlined,
  ColumnWidthOutlined,
  LayoutOutlined,
  SettingOutlined,
  SkinOutlined,
  TranslationOutlined,
  UndoOutlined,
} from "@ant-design/icons";
import type { ReactNode } from "react";
import { useI18n } from "../i18n/I18nContext";
import { THEME_COLORS, useTheme } from "../theme/ThemeContext";
import {
  useLayoutConfig,
  type ContentWidth,
  type Density,
  type NavMode,
  type NavStyle,
  type RadiusSize,
} from "./LayoutContext";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:41
// 新增内容：外观与布局设置抽屉。主题、导航布局、内容宽度、导航风格、圆角、密度均可实时切换。

function Section({
  icon,
  title,
  children,
}: {
  icon: ReactNode;
  title: string;
  children: ReactNode;
}) {
  return (
    <section className="settings-section">
      <div className="settings-section-title">
        <span className="settings-section-icon">{icon}</span>
        <span>{title}</span>
      </div>
      {children}
    </section>
  );
}

export function SettingsDrawer() {
  const { t, lang, setLang } = useI18n();
  const {
    mode,
    resolvedMode,
    primaryColor,
    setMode,
    setPrimaryColor,
    resetTheme,
  } = useTheme();
  const { layout, setLayout, resetLayout, settingsOpen, closeSettings } = useLayoutConfig();

  const layoutOptions: { value: NavMode; label: string; desc: string }[] = [
    { value: "top", label: t("settings.layout.top"), desc: t("settings.layout.topDesc") },
    { value: "side", label: t("settings.layout.side"), desc: t("settings.layout.sideDesc") },
    { value: "mix", label: t("settings.layout.mix"), desc: t("settings.layout.mixDesc") },
  ];

  return (
    <Drawer
      open={settingsOpen}
      onClose={closeSettings}
      width={400}
      className="settings-drawer"
      title={
        <div className="settings-head">
          <span className="settings-head-icon">
            <SettingOutlined />
          </span>
          <div>
            <strong>{t("settings.title")}</strong>
            <small>{t("settings.subtitle")}</small>
          </div>
        </div>
      }
    >
      <Section icon={<SkinOutlined />} title={t("settings.theme")}>
        <Segmented
          block
          value={mode}
          onChange={(value) => setMode(value as "light" | "dark" | "system")}
          options={[
            { label: t("theme.light"), value: "light" },
            { label: t("theme.dark"), value: "dark" },
            { label: t("theme.system"), value: "system" },
          ]}
        />
        <div className="settings-subtitle">{t("theme.color")}</div>
        <div className="settings-colors">
          {THEME_COLORS.map((item) => (
            <button
              key={item.value}
              type="button"
              className={`settings-color${primaryColor === item.value ? " active" : ""}`}
              style={{ backgroundColor: item.value }}
              onClick={() => setPrimaryColor(item.value)}
              aria-label={item.name}
              title={item.name}
            >
              {primaryColor === item.value ? <CheckOutlined /> : null}
            </button>
          ))}
        </div>
        <Button type="link" size="small" className="settings-inline-reset" onClick={resetTheme}>
          {t("theme.reset")}
        </Button>
      </Section>

      <Section icon={<TranslationOutlined />} title={t("settings.language")}>
        <Segmented
          block
          value={lang}
          onChange={(value) => setLang(value as "zh" | "en" | "de" | "ja")}
          options={[
            { label: "中文", value: "zh" },
            { label: "EN", value: "en" },
            { label: "DE", value: "de" },
            { label: "日本語", value: "ja" },
          ]}
        />
      </Section>

      <Section icon={<LayoutOutlined />} title={t("settings.layout")}>
        <div className="layout-options">
          {layoutOptions.map((option) => {
            const active = layout.navMode === option.value;
            return (
              <button
                key={option.value}
                type="button"
                className={`layout-option${active ? " active" : ""}`}
                onClick={() => setLayout({ navMode: option.value })}
              >
                <span className={`layout-thumb layout-thumb-${option.value}`} aria-hidden="true">
                  <span className="thumb-bar" />
                  <span className="thumb-side" />
                  <span className="thumb-block thumb-block-a" />
                  <span className="thumb-block thumb-block-b" />
                </span>
                <span className="layout-option-copy">
                  <strong>{option.label}</strong>
                  <small>{option.desc}</small>
                </span>
                {active ? <CheckCircleFilled className="layout-check" /> : null}
              </button>
            );
          })}
        </div>
      </Section>

      <Section icon={<ColumnWidthOutlined />} title={t("settings.width")}>
        <Segmented
          block
          value={layout.contentWidth}
          onChange={(value) => setLayout({ contentWidth: value as ContentWidth })}
          options={[
            { label: t("settings.width.fixed"), value: "fixed" },
            { label: t("settings.width.fluid"), value: "fluid" },
          ]}
        />
      </Section>

      <Section icon={<AppstoreOutlined />} title={t("settings.navStyle")}>
        <Segmented
          block
          value={layout.navStyle}
          onChange={(value) => setLayout({ navStyle: value as NavStyle })}
          options={[
            { label: t("settings.navStyle.glass"), value: "glass" },
            { label: t("settings.navStyle.gradient"), value: "gradient" },
            { label: t("settings.navStyle.solid"), value: "solid" },
          ]}
        />
      </Section>

      <Section icon={<BorderOutlined />} title={t("settings.radius")}>
        <Segmented
          block
          value={layout.radius}
          onChange={(value) => setLayout({ radius: value as RadiusSize })}
          options={[
            { label: t("settings.radius.small"), value: "small" },
            { label: t("settings.radius.medium"), value: "medium" },
            { label: t("settings.radius.large"), value: "large" },
          ]}
        />
      </Section>

      <Section icon={<BgColorsOutlined />} title={t("settings.density")}>
        <Segmented
          block
          value={layout.density}
          onChange={(value) => setLayout({ density: value as Density })}
          options={[
            { label: t("settings.density.comfortable"), value: "comfortable" },
            { label: t("settings.density.compact"), value: "compact" },
          ]}
        />
      </Section>

      <Button block className="settings-reset" icon={<UndoOutlined />} onClick={resetLayout}>
        {t("settings.reset")}
      </Button>

      <div className="settings-hint">
        {resolvedMode === "dark" ? "Dark" : "Light"} · v2.0
      </div>
    </Drawer>
  );
}
