import { useState } from "react";
import { Link } from "react-router-dom";
import { Button, Input, message } from "antd";
import {
  GithubOutlined,
  GlobalOutlined,
  LinkOutlined,
  MailOutlined,
  QqOutlined,
  SendOutlined,
  TwitterOutlined,
} from "@ant-design/icons";
import { RSS_URL, SITEMAP_URL } from "../../config/APIURL";
import { OPEN_SOURCE_URL } from "../../config/siteLinks";
import { useI18n } from "../../i18n/I18nContext";
import { subscribeNewsletter } from "../../services/site";
import "./foot.scss";

// 修改人：fgz
// 修改时间：2026-12-04 11:58
// 修改内容：页脚改为轻量单行布局，与新的玻璃拟态外壳统一，不再使用大块深色渐变。
// 修改人：fgz
// 修改时间：2026-12-21 18:10
// 修改内容：页脚补充友链入口与邮件订阅表单，发布新文章时可通知订阅者。
export function Foot() {
  const year = new Date().getFullYear();
  const { t } = useI18n();
  const [email, setEmail] = useState("");
  const [subscribing, setSubscribing] = useState(false);

  const handleSubscribe = async (): Promise<void> => {
    if (!email.trim()) {
      message.warning(t("foot.emailRequired"));
      return;
    }
    setSubscribing(true);
    try {
      await subscribeNewsletter(email.trim());
      message.success(t("foot.subscribeSuccess"));
      setEmail("");
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("foot.subscribeError"));
    } finally {
      setSubscribing(false);
    }
  };

  return (
    <footer id="foot">
      <div className="foot-inner">
        <div className="foot-brand">
          <span className="foot-mark">F</span>
          <div>
            <strong>Blog.Fu</strong>
            <small>© {year} Fu GuangZhi</small>
          </div>
        </div>

        <nav className="foot-links">
          <a href={OPEN_SOURCE_URL} target="_blank" rel="noreferrer">
            <GithubOutlined /> GitHub
          </a>
          <a href="mailto:FuGuangzhi1@outlook.com">
            <MailOutlined /> Email
          </a>
          <span>
            <QqOutlined /> 31159950559
          </span>
          <span>
            <TwitterOutlined /> @Bec0meHero
          </span>
          <Link to="/links">
            <LinkOutlined /> {t("nav.links")}
          </Link>
          <a href={RSS_URL} target="_blank" rel="noreferrer">
            <LinkOutlined /> RSS
          </a>
          <a href={SITEMAP_URL} target="_blank" rel="noreferrer">
            <GlobalOutlined /> Sitemap
          </a>
        </nav>

        <div className="foot-subscribe">
          <Input
            size="small"
            type="email"
            value={email}
            placeholder={t("foot.subscribePlaceholder")}
            aria-label={t("foot.subscribePlaceholder")}
            onChange={(event) => setEmail(event.target.value)}
            onPressEnter={() => void handleSubscribe()}
          />
          <Button
            size="small"
            type="primary"
            icon={<SendOutlined />}
            loading={subscribing}
            onClick={() => void handleSubscribe()}
          >
            {t("foot.subscribe")}
          </Button>
        </div>

        <div className="foot-note">Built with React 19 · Ant Design 6</div>
      </div>
    </footer>
  );
}
