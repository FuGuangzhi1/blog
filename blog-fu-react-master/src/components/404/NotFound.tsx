import { Link } from "react-router-dom";
import { useI18n } from "../../i18n/I18nContext";
import { usePageMeta } from "../../hooks/usePageMeta";
import "./notFound.scss";

// 修改人：fgz 修改时间：2026-12-04 02:18
// 修改内容：404 页接入国际化并增加返回首页入口。
export const NotFound = () => {
  const { t } = useI18n();
  usePageMeta({ title: t("notFound.title") });
  return (
    <div className="all">
      <div className="warning">ERROR 404</div>
      <p>{t("notFound.title")}</p>
      <Link to="/main">{t("notFound.back")}</Link>
    </div>
  );
};
