import { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import {
  ArrowRightOutlined,
  CalendarOutlined,
  CompassOutlined,
  EnvironmentOutlined,
  FireOutlined,
  GithubOutlined,
  MailOutlined,
  QqOutlined,
  ReadOutlined,
  ThunderboltOutlined,
  ToolOutlined,
  UserOutlined,
} from "@ant-design/icons";
import { Avatar, Button, Empty, Skeleton, message } from "antd";
import { useI18n } from "../../i18n/I18nContext";
import { usePageMeta } from "../../hooks/usePageMeta";
import { useAuth } from "../../auth/AuthContext";
import { getArticleList, getArticleTypes } from "../../services/blog";
import { getSiteInfo } from "../../services/site";
import { ArticleItem, ArticleType, SiteInfo } from "../../types/blog";
import { assetUrl } from "../../config/APIURL";
import { OPEN_SOURCE_URL } from "../../config/siteLinks";
import "./main.scss";

// 修改人：fgz
// 修改时间：2026-12-04 12:04
// 修改内容：首页整体重构。新增 Hero 区、精选文章、作者卡、分类与快速入口，
//           由布局外壳决定导航形态，页面本身专注内容展示。

function stripMarkdown(text?: string): string {
  if (!text) {
    return "";
  }
  return text
    .replace(/```[\s\S]*?```/g, " ")
    .replace(/`[^`]*`/g, " ")
    .replace(/!\[[^\]]*]\([^)]*\)/g, " ")
    .replace(/\[([^\]]*)]\([^)]*\)/g, "$1")
    .replace(/[#>*_~-]+/g, " ")
    .replace(/\s+/g, " ")
    .trim();
}

function formatDate(value?: string): string {
  if (!value) {
    return "-";
  }
  return new Date(value).toLocaleDateString(undefined, {
    year: "numeric",
    month: "short",
    day: "numeric",
  });
}

function StoryCard({
  article,
  index,
  featured = false,
}: {
  article: ArticleItem;
  index: number;
  featured?: boolean;
}) {
  const { t } = useI18n();
  const navigate = useNavigate();
  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：文章卡改为跳转独立详情路由 /blog/:id，与 Route.tsx 的 blog/:id 匹配，
  //           原 /blog?articleId= 查询参数无法打开详情页。
  // 修改人：fgz 修改时间：2026-12-10 22:45 修改内容：React Router v7 的 navigate 返回 void|Promise，显式丢弃 Promise 以保持事件处理器类型。
  const open = (): void => {
    void navigate(`/blog/${article.id}`);
  };

  return (
    <article
      className={`story-card${featured ? " story-card-featured" : ""}`}
      role="button"
      tabIndex={0}
      onClick={open}
      onKeyDown={(event) => {
        if (event.key === "Enter" || event.key === " ") {
          open();
        }
      }}
    >
      <div
        className={`story-cover${article.coverImg ? " has-image" : ""}`}
        style={article.coverImg ? { backgroundImage: `url(${article.coverImg})` } : undefined}
      >
        {!article.coverImg ? (
          <span className="story-cover-index">{String(index + 1).padStart(2, "0")}</span>
        ) : null}
        <span className="story-cover-shine" aria-hidden="true" />
        {article.articleTypeName ? <span className="story-tag">{article.articleTypeName}</span> : null}
      </div>

      <div className="story-body">
        <h3 className="story-title">{article.title ?? t("blog.noTitle")}</h3>
        <p className="story-summary">{stripMarkdown(article.summary) || t("blog.noTitle")}</p>
        <div className="story-meta">
          <span>
            <CalendarOutlined /> {formatDate(article.createTime)}
          </span>
          <span>
            <FireOutlined /> {article.heat ?? 0}
          </span>
          <span className="story-more">
            {t("common.readMore")} <ArrowRightOutlined />
          </span>
        </div>
      </div>
    </article>
  );
}

function ProfileCard({
  articleCount,
  categoryCount,
  heat,
  site,
}: {
  articleCount: number;
  categoryCount: number;
  heat: number;
  site: SiteInfo | null;
}) {
  const { t } = useI18n();
  const role = t("home.profileRole");
  // 修改人：fgz 修改时间：2026-12-04 12:50
  // 修改内容：后端 authorBio 与角色文案相同时不再重复展示，回落到站内默认简介。
  const bio =
    site?.authorBio && site.authorBio !== role ? site.authorBio : t("home.profileBio");

  return (
    <section className="side-card profile-card">
      <div className="profile-hero">
        <span className="profile-ring" aria-hidden="true" />
        <Avatar
          size={76}
          className="profile-avatar"
          icon={<UserOutlined />}
          src={assetUrl(site?.authorAvatar) || undefined}
        />
        <span className="profile-status">
          <i /> {t("home.eyebrow")}
        </span>
        <h3>{site?.authorName || "Fu GuangZhi"}</h3>
        <p className="profile-role">{role}</p>
        <p className="profile-bio">{bio}</p>
        <div className="profile-location">
          <EnvironmentOutlined /> {site?.location || t("home.location")}
        </div>
      </div>

      <div className="profile-stats">
        <div>
          <strong>{site?.articleCount ?? articleCount}</strong>
          <span>{t("home.statsArticles")}</span>
        </div>
        <div>
          <strong>{site?.categories?.length ?? categoryCount}</strong>
          <span>{t("home.statsCategories")}</span>
        </div>
        <div>
          <strong>{site?.totalHeat ?? heat}</strong>
          <span>{t("home.statsViews")}</span>
        </div>
      </div>

      <div className="profile-social">
        <a
          href={OPEN_SOURCE_URL}
          target="_blank"
          rel="noreferrer"
          aria-label="GitHub"
        >
          <GithubOutlined />
        </a>
        <a href="mailto:FuGuangzhi1@outlook.com" aria-label="Email">
          <MailOutlined />
        </a>
        <span aria-label="QQ">
          <QqOutlined />
        </span>
      </div>
    </section>
  );
}

function CategoryCard({ types }: { types: ArticleType[] }) {
  const { t } = useI18n();
  const navigate = useNavigate();

  return (
    <section className="side-card category-card">
      <div className="side-card-head">
        <h3>{t("main.articleTypes")}</h3>
        <span>{types.length}</span>
      </div>
      <div className="category-list">
        {types.length === 0 ? (
          <span className="side-empty">{t("main.noArticles")}</span>
        ) : (
          types.map((type) => (
            <button
              key={type.id}
              type="button"
              className="category-pill"
              onClick={() => navigate(`/blog?typeId=${type.id}`)}
            >
              {type.name}
              <ArrowRightOutlined />
            </button>
          ))
        )}
      </div>
    </section>
  );
}

function QuickLinksCard() {
  const { t } = useI18n();
  const navigate = useNavigate();

  return (
    <section className="side-card quick-card">
      <div className="side-card-head">
        <h3>{t("home.quickLinks")}</h3>
        <CompassOutlined />
      </div>
      <div className="quick-list">
        <button type="button" onClick={() => navigate("/creation")}>
          <span className="quick-icon"><ReadOutlined /></span>
          <span className="quick-copy">
            <strong>{t("home.create")}</strong>
            <small>{t("creation.subtitle")}</small>
          </span>
          <ArrowRightOutlined />
        </button>
        <button type="button" onClick={() => navigate("/eggs")}>
          <span className="quick-icon"><ToolOutlined /></span>
          <span className="quick-copy">
            <strong>{t("home.tools")}</strong>
            <small>{t("nav.eggs")}</small>
          </span>
          <ArrowRightOutlined />
        </button>
      </div>
    </section>
  );
}

export default function Main() {
  const { t } = useI18n();
  // 新增人：fgz 新增时间：2026-12-05 16:48 新增内容：首页按路由更新 title/description。
  usePageMeta({ title: t("nav.main"), description: t("home.subtitle") });
  const { isAuthenticated } = useAuth();
  const navigate = useNavigate();
  const [articles, setArticles] = useState<ArticleItem[]>([]);
  const [types, setTypes] = useState<ArticleType[]>([]);
  const [total, setTotal] = useState(0);
  const [loading, setLoading] = useState(true);
  const [site, setSite] = useState<SiteInfo | null>(null);

  useEffect(() => {
    getSiteInfo()
      .then((info) => setSite(info ?? null))
      .catch(() => setSite(null));
  }, []);

  useEffect(() => {
    let disposed = false;
    setLoading(true);
    Promise.all([getArticleList({ page: 1, size: 7 }), getArticleTypes()])
      .then(([articleResult, typeList]) => {
        if (!disposed) {
          setArticles(articleResult.items);
          setTotal(articleResult.total);
          setTypes(typeList);
        }
      })
      .catch((error) => {
        if (!disposed) {
          message.error(error instanceof Error ? error.message : t("main.loadError"));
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

  const heat = useMemo(
    () => articles.reduce((sum, article) => sum + (article.heat ?? 0), 0),
    [articles]
  );
  const featured = articles[0];
  const rest = articles.slice(1);

  return (
    <div id="home-page">
      <section className="home-hero">
        <div className="hero-copy">
          <span className="hero-eyebrow">
            <i /> {t("home.eyebrow")}
          </span>
          <h1>
            {t("home.title")}
            <span>{t("home.titleAccent")}</span>
          </h1>
          <p className="hero-subtitle">{t("home.subtitle")}</p>
          <div className="hero-actions">
            <Button
              type="primary"
              size="large"
              className="hero-primary"
              icon={<ReadOutlined />}
              onClick={() => navigate("/blog")}
            >
              {t("home.readArticles")}
            </Button>
            <Button
              size="large"
              className="hero-secondary"
              icon={<ThunderboltOutlined />}
              onClick={() => navigate(isAuthenticated ? "/creation/new" : "/login?redirect=%2Fcreation%2Fnew")}
            >
              {t("home.startWriting")}
            </Button>
          </div>
          <div className="hero-stats">
            <div>
              <strong>{total}</strong>
              <span>{t("home.statsArticles")}</span>
            </div>
            <div>
              <strong>{types.length}</strong>
              <span>{t("home.statsCategories")}</span>
            </div>
            <div>
              <strong>{heat}</strong>
              <span>{t("home.statsViews")}</span>
            </div>
          </div>
        </div>

        <div className="hero-visual" aria-hidden="true">
          <span className="hero-halo" />
          <span className="hero-orbit hero-orbit-a" />
          <span className="hero-orbit hero-orbit-b" />
          <div className="hero-code-card">
            <div className="hero-code-head">
              <span className="dot dot-red" />
              <span className="dot dot-yellow" />
              <span className="dot dot-green" />
              <em>blog.tsx</em>
            </div>
            <pre>
{`const blog = {
  author: "Fu GuangZhi",
  stack: ["React 19", ".NET 10"],
  theme: "dynamic",
  layouts: ["top", "side", "mix"],
  idea: "code + life"
};`}
            </pre>
          </div>
          <div className="hero-float-card">
            <span className="hero-float-icon"><ThunderboltOutlined /></span>
            <div>
              <strong>Building in public</strong>
              <small>React · .NET · Design</small>
            </div>
          </div>
          <div className="hero-float-badge">v2.0</div>
        </div>
      </section>

      <div className="home-layout">
        <div className="home-feed">
          <div className="section-head">
            <div>
              <span className="section-kicker">LATEST</span>
              <h2>{t("home.latest")}</h2>
            </div>
            <Button type="text" className="section-link" onClick={() => navigate("/blog")}>
              {t("home.viewAll")} <ArrowRightOutlined />
            </Button>
          </div>

          {loading ? (
            <div className="story-skeleton">
              <Skeleton active paragraph={{ rows: 4 }} />
              <Skeleton active paragraph={{ rows: 3 }} />
            </div>
          ) : featured ? (
            <div className="story-list">
              <StoryCard article={featured} index={0} featured />
              <div className="story-grid">
                {rest.map((article, index) => (
                  <StoryCard key={article.id} article={article} index={index + 1} />
                ))}
              </div>
            </div>
          ) : (
            <div className="home-empty">
              <Empty description={t("home.noArticles")}>
                <Button type="primary" onClick={() => navigate("/creation")}>
                  {t("home.startWriting")}
                </Button>
              </Empty>
            </div>
          )}
        </div>

        <aside className="home-aside">
          <ProfileCard
            articleCount={total}
            categoryCount={types.length}
            heat={heat}
            site={site}
          />
          <CategoryCard types={types} />
          <QuickLinksCard />
        </aside>
      </div>
    </div>
  );
}
