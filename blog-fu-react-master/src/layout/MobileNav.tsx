import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Button, Drawer } from "antd";
import { MenuOutlined, PlusOutlined } from "@ant-design/icons";
import { Brand } from "./Brand";
import { NavItems } from "./NavItems";
import { UserActions } from "./UserActions";
import { useI18n } from "../i18n/I18nContext";
import "./layout.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:38
// 新增内容：移动端导航。桌面布局在窄屏隐藏，统一由这个顶部栏 + 左侧抽屉接管。
export function MobileNav() {
  const { t } = useI18n();
  const navigate = useNavigate();
  const [open, setOpen] = useState(false);

  return (
    <>
      <header className="mobile-nav">
        <Button
          type="text"
          className="mobile-nav-menu"
          icon={<MenuOutlined />}
          onClick={() => setOpen(true)}
          aria-label={t("nav.menu")}
        />
        <Brand subtitle={false} />
        <div className="mobile-nav-actions">
          <UserActions compact />
        </div>
      </header>

      <Drawer
        open={open}
        placement="left"
        width={300}
        className="mobile-nav-drawer"
        onClose={() => setOpen(false)}
        title={<Brand />}
      >
        <div className="mobile-drawer-body">
          <span className="side-nav-caption">{t("nav.menu")}</span>
          <NavItems vertical onNavigate={() => setOpen(false)} />
          <Button
            type="primary"
            block
            icon={<PlusOutlined />}
            className="mobile-create"
            onClick={() => {
              setOpen(false);
              navigate("/creation/new");
            }}
          >
            {t("nav.write")}
          </Button>
        </div>
      </Drawer>
    </>
  );
}
