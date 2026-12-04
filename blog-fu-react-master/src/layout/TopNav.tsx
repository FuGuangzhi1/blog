import { Brand } from "./Brand";
import { NavItems } from "./NavItems";
import { UserActions } from "./UserActions";
import { useI18n } from "../i18n/I18nContext";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:32
// 新增内容：顶部导航。普通模式展示完整菜单，mix 模式只保留品牌与操作区（菜单在侧边栏）。
export function TopNav({ mix = false }: { mix?: boolean }) {
  const { t } = useI18n();

  return (
    <header className={`top-nav${mix ? " top-nav-mix" : ""}`}>
      <div className="top-nav-inner">
        <Brand />
        {mix ? (
          <div className="top-nav-mix-note">
            <span className="top-nav-mix-dot" />
            {t("brand.tagline")}
          </div>
        ) : (
          <NavItems />
        )}
        <div className="top-nav-actions">
          <UserActions />
        </div>
      </div>
    </header>
  );
}
