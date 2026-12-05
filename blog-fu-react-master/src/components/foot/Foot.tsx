import {
  GithubOutlined,
  GlobalOutlined,
  LinkOutlined,
  MailOutlined,
  QqOutlined,
  TwitterOutlined,
} from "@ant-design/icons";
import { RSS_URL, SITEMAP_URL } from "../../config/APIURL";
import { OPEN_SOURCE_URL } from "../../config/siteLinks";
import "./foot.scss";

// 修改人：fgz
// 修改时间：2026-12-04 11:58
// 修改内容：页脚改为轻量单行布局，与新的玻璃拟态外壳统一，不再使用大块深色渐变。
export function Foot() {
  const year = new Date().getFullYear();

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
          <a href={RSS_URL} target="_blank" rel="noreferrer">
            <LinkOutlined /> RSS
          </a>
          <a href={SITEMAP_URL} target="_blank" rel="noreferrer">
            <GlobalOutlined /> Sitemap
          </a>
        </nav>

        <div className="foot-note">Built with React 19 · Ant Design 6</div>
      </div>
    </footer>
  );
}
