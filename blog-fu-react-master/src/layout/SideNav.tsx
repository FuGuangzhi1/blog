import { useNavigate } from "react-router-dom";
import { Button } from "antd";
import { PlusOutlined } from "@ant-design/icons";
import { Brand } from "./Brand";
import { NavItems } from "./NavItems";
import { useI18n } from "../i18n/I18nContext";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:34
// 新增内容：侧边导航。side 模式带品牌，mix 模式与顶栏组合时隐藏品牌。
export function SideNav({ withBrand = true }: { withBrand?: boolean }) {
  const { t } = useI18n();
  const navigate = useNavigate();

  return (
    <aside className="side-nav">
      <div className="side-nav-inner">
        {withBrand ? (
          <div className="side-brand">
            <Brand />
          </div>
        ) : (
          <div className="side-nav-top-space" />
        )}

        <div className="side-nav-group">
          <span className="side-nav-caption">{t("nav.menu")}</span>
          <NavItems vertical />
        </div>

        <Button
          type="primary"
          block
          className="side-create"
          icon={<PlusOutlined />}
          onClick={() => navigate("/creation/new")}
        >
          {t("nav.write")}
        </Button>

        <div className="side-nav-fill" />

        <div className="side-quote">
          <span className="side-quote-mark">“</span>
          <p>Stay curious.<br />Keep building.</p>
          <span className="side-quote-line" />
        </div>

        <div className="side-nav-foot">Blog.Fu · 2026</div>
      </div>
    </aside>
  );
}
