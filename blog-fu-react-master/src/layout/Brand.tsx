import { useNavigate } from "react-router-dom";
import { useI18n } from "../i18n/I18nContext";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:26
// 新增内容：全站品牌标识。顶部导航、侧边栏、移动端与登录页复用同一个组件。

interface BrandProps {
  compact?: boolean;
  subtitle?: boolean;
}

export function Brand({ compact = false, subtitle = true }: BrandProps) {
  const { t } = useI18n();
  const navigate = useNavigate();

  return (
    <button
      type="button"
      className={`brand${compact ? " brand-compact" : ""}`}
      onClick={() => navigate("/main")}
      aria-label="Blog.Fu"
    >
      <span className="brand-mark">
        <span className="brand-mark-letter">F</span>
        <span className="brand-mark-dot" />
      </span>
      {!compact ? (
        <span className="brand-text">
          <strong>Blog.Fu</strong>
          {subtitle ? <small>{t("brand.tagline")}</small> : null}
        </span>
      ) : null}
    </button>
  );
}
