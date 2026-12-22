import { useEffect, useState } from "react";
import { Avatar, Card, Empty, Spin, message } from "antd";
import { LinkOutlined } from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { getFriendLinks } from "../../services/site";
import { FriendLinkItem } from "../../types/blog";
import { usePageMeta } from "../../hooks/usePageMeta";
import "./blog.scss";

// 新增人：fgz
// 新增时间：2026-12-21 18:10
// 新增内容：友情链接页。展示后台配置并设为可见的友链卡片。
export default function FriendLinks() {
  const { t } = useI18n();
  const [loading, setLoading] = useState(true);
  const [links, setLinks] = useState<FriendLinkItem[]>([]);

  usePageMeta({ title: t("links.title"), description: t("links.subtitle") });

  useEffect(() => {
    let disposed = false;
    getFriendLinks()
      .then((items) => {
        if (!disposed) {
          setLinks(items);
        }
      })
      .catch((error) => {
        if (!disposed) {
          message.error(error instanceof Error ? error.message : t("links.loadError"));
          setLinks([]);
        }
      })
      .finally(() => {
        if (!disposed) {
          setLoading(false);
        }
      });
    return () => {
      disposed = true;
    };
  }, [t]);

  return (
    <div id="blog" className="friend-links-page">
      <div className="page-hero">
        <div>
          <span className="page-kicker">{t("links.kicker")}</span>
          <h1>{t("links.title")}</h1>
          <p>{t("links.subtitle")}</p>
        </div>
        <LinkOutlined className="links-hero-icon" />
      </div>

      <Spin spinning={loading}>
        {links.length === 0 && !loading ? (
          <Empty description={t("links.empty")} />
        ) : (
          <div className="friend-link-grid">
            {links.map((link) => (
              <a
                key={link.id}
                className="friend-link-item"
                href={link.url}
                target="_blank"
                rel="noreferrer"
              >
                <Card hoverable>
                  <div className="friend-link-head">
                    <Avatar src={link.avatarUrl || undefined} size={48}>
                      {(link.name || "?").charAt(0).toUpperCase()}
                    </Avatar>
                    <strong>{link.name}</strong>
                  </div>
                  {link.description ? (
                    <p className="friend-link-desc">{link.description}</p>
                  ) : null}
                  <span className="friend-link-url">{link.url}</span>
                </Card>
              </a>
            ))}
          </div>
        )}
      </Spin>
    </div>
  );
}
