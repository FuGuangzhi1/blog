import { useLocation } from "react-router-dom";
import { UserActions } from "./UserActions";
import { useI18n } from "../i18n/I18nContext";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:36
// 新增内容：侧边布局的内容区顶栏，显示当前页面标题与操作区。
function usePageTitle(): string {
  const { pathname } = useLocation();
  const { t } = useI18n();

  if (pathname.startsWith("/creation/new")) {
    return t("editor.newTitle");
  }
  if (pathname.startsWith("/creation/edit")) {
    return t("editor.editTitle");
  }
  if (pathname.startsWith("/creation")) {
    return t("creation.title");
  }
  if (pathname.startsWith("/blog")) {
    return t("nav.blog");
  }
  if (pathname.startsWith("/diary")) {
    return t("nav.diary");
  }
  if (pathname.startsWith("/gallery")) {
    return t("nav.gallery");
  }
  if (pathname.startsWith("/about")) {
    return t("nav.about");
  }
  if (pathname.startsWith("/eggs")) {
    return t("nav.eggs");
  }
  return t("nav.main");
}

export function PageTopBar() {
  const title = usePageTitle();

  return (
    <div className="page-topbar">
      <div className="page-topbar-title">
        <span className="page-topbar-kicker">BLOG.FU</span>
        <h2>{title}</h2>
      </div>
      <UserActions compact />
    </div>
  );
}
