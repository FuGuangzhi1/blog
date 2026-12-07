import { useNavigate } from "react-router-dom";
import { Avatar, Button, Dropdown, Tooltip, message } from "antd";
import type { MenuProps } from "antd";
import {
  EditOutlined,
  LoginOutlined,
  LogoutOutlined,
  MoonOutlined,
  SettingOutlined,
  SunOutlined,
  TranslationOutlined,
  UserOutlined,
} from "@ant-design/icons";
import { useAuth } from "../auth/AuthContext";
import { useI18n, type Lang } from "../i18n/I18nContext";
import { useTheme } from "../theme/ThemeContext";
import { useLayoutConfig } from "./LayoutContext";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:29
// 新增内容：导航右侧操作区：写文章、主题快捷切换、外观设置、登录/用户菜单。
//           compact 模式用于窄屏与侧边栏顶部，隐藏写文章按钮和主题快捷按钮。

const LANGUAGE_ORDER: Lang[] = ["zh", "en", "de", "ja"];
const LANGUAGE_LABELS: Record<Lang, string> = { zh: "中文", en: "English", de: "Deutsch", ja: "日本語" };

function nextLanguage(lang: Lang): Lang {
  return LANGUAGE_ORDER[(LANGUAGE_ORDER.indexOf(lang) + 1) % LANGUAGE_ORDER.length];
}

function nextLanguageLabel(lang: Lang): string {
  return LANGUAGE_LABELS[nextLanguage(lang)];
}

export function UserActions({ compact = false }: { compact?: boolean }) {
  const { t, lang, setLang } = useI18n();
  const { user, isAuthenticated, logout } = useAuth();
  const { resolvedMode, setMode } = useTheme();
  const { openSettings } = useLayoutConfig();
  const navigate = useNavigate();

  const displayName = user?.nickName || user?.account || t("auth.userFallback");
  const initial = displayName.trim().charAt(0).toUpperCase() || "U";

  const userMenuItems: MenuProps["items"] = [
    { key: "creation", icon: <EditOutlined />, label: t("auth.myArticles") },
    { key: "settings", icon: <SettingOutlined />, label: t("settings.open") },
    { type: "divider" },
    { key: "logout", icon: <LogoutOutlined />, label: t("auth.logout"), danger: true },
  ];

  return (
    <div className={`user-actions${compact ? " user-actions-compact" : ""}`}>
      {!compact ? (
        <Button
          type="primary"
          className="action-create"
          icon={<EditOutlined />}
          onClick={() => navigate("/creation/new")}
        >
          {t("nav.write")}
        </Button>
      ) : null}

      <div className="action-icons">
        {!compact ? (
          <Tooltip title={t("theme.button")}>
            <Button
              type="text"
              className="action-btn"
              icon={resolvedMode === "dark" ? <MoonOutlined /> : <SunOutlined />}
              onClick={() => setMode(resolvedMode === "dark" ? "light" : "dark")}
              aria-label={t("theme.button")}
            />
          </Tooltip>
        ) : null}
        {!compact ? (
          <Tooltip title={nextLanguageLabel(lang)}>
            <Button
              type="text"
              className="action-btn"
              icon={<TranslationOutlined />}
              onClick={() => setLang(nextLanguage(lang))}
              aria-label={nextLanguageLabel(lang)}
            />
          </Tooltip>
        ) : null}
        <Tooltip title={t("settings.open")}>
          <Button
            type="text"
            className="action-btn"
            icon={<SettingOutlined />}
            onClick={openSettings}
            aria-label={t("settings.open")}
          />
        </Tooltip>
      </div>

      {isAuthenticated ? (
        <Dropdown
          trigger={["click"]}
          placement="bottomRight"
          menu={{
            items: userMenuItems,
            onClick: ({ key }) => {
              if (key === "creation") {
                navigate("/creation");
                return;
              }
              if (key === "settings") {
                openSettings();
                return;
              }
              if (key === "logout") {
                logout();
                message.success(t("auth.logout"));
                navigate("/main");
              }
            },
          }}
        >
          <button type="button" className="user-chip">
            <Avatar
              size={28}
              className="user-avatar"
              src={user?.avatarUrl || undefined}
              icon={!user?.avatarUrl ? <UserOutlined /> : undefined}
            >
              {!user?.avatarUrl ? initial : null}
            </Avatar>
            <span className="user-chip-name">{displayName}</span>
          </button>
        </Dropdown>
      ) : (
        <Button
          type="text"
          className="action-login"
          icon={<LoginOutlined />}
          onClick={() => navigate("/login")}
        >
          {t("auth.login")}
        </Button>
      )}
    </div>
  );
}
