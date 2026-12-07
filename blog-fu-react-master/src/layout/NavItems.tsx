import { NavLink } from "react-router-dom";
import { menuData } from "../components/head/headData";
import { useI18n } from "../i18n/I18nContext";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:27
// 新增内容：导航菜单。横向用于顶部导航，纵向用于侧边栏与移动端抽屉。

interface NavItemsProps {
  vertical?: boolean;
  onNavigate?: () => void;
}

export function NavItems({ vertical = false, onNavigate }: NavItemsProps) {
  const { t } = useI18n();

  return (
    <nav
      className={`nav-items ${vertical ? "nav-items-vertical" : "nav-items-horizontal"}`}
      aria-label={t("nav.menu")}
    >
      {menuData.map((item) => {
        const Icon = item.icon;
        return (
          <NavLink
            key={item.url}
            to={`/${item.url}`}
            title={t(item.key)}
            className={({ isActive }) => `nav-item${isActive ? " active" : ""}`}
            onClick={onNavigate}
          >
            <span className="nav-item-icon">
              <Icon />
            </span>
            <span className="nav-item-label">{t(item.key)}</span>
            <span className="nav-item-glow" aria-hidden="true" />
          </NavLink>
        );
      })}
    </nav>
  );
}
