import { useEffect, useState } from "react";
import { OPEN_SOURCE_URL } from "../../config/siteLinks";
import {
  Alert,
  Avatar,
  Button,
  Card,
  Empty,
  Space,
  Spin,
  Statistic,
  Tag,
  Typography,
  message,
} from "antd";
import {
  FileTextOutlined,
  GithubOutlined,
  MailOutlined,
  MessageOutlined,
  PictureOutlined,
  ReadOutlined,
  UserOutlined,
} from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { usePageMeta } from "../../hooks/usePageMeta";
import {
  AuthorSummary,
  CommentItem,
  DiaryItem,
  SiteInfo,
  SiteStats,
} from "../../types/blog";
import { getLatestComments } from "../../services/blog";
import {
  getAuthorList,
  getRandomDiary,
  getSiteInfo,
  getSiteStats,
} from "../../services/site";
import { RSS_URL, SITEMAP_URL, assetUrl } from "../../config/APIURL";
import "./about.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:25
// 新增内容：关于页。展示站点信息、统计、公告、分类、作者、最新评论与随机日记。
export default function About() {
  const { t } = useI18n();
  usePageMeta({ title: t("nav.about"), description: t("home.profileBio") });
  const [info, setInfo] = useState<SiteInfo | null>(null);
  const [stats, setStats] = useState<SiteStats | null>(null);
  const [authors, setAuthors] = useState<AuthorSummary[]>([]);
  const [comments, setComments] = useState<CommentItem[]>([]);
  const [diary, setDiary] = useState<DiaryItem | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let disposed = false;
    setLoading(true);
    Promise.all([
      getSiteInfo(),
      getSiteStats(),
      getAuthorList(5),
      getLatestComments(5),
      getRandomDiary(),
    ])
      .then(([siteInfo, siteStats, authorList, commentList, randomDiary]) => {
        if (disposed) {
          return;
        }
        setInfo(siteInfo ?? null);
        setStats(siteStats ?? null);
        setAuthors(authorList);
        setComments(commentList);
        setDiary(randomDiary ?? null);
      })
      .catch((error) => {
        if (!disposed) {
          message.error(error instanceof Error ? error.message : t("about.loadError"));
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

  const displayStats = stats ?? info;

  return (
    <div id="about">
      <Spin spinning={loading}>
        <section className="about-hero">
          <Avatar
            size={84}
            icon={<UserOutlined />}
            src={assetUrl(info?.authorAvatar) || undefined}
          />
          <div className="about-hero-text">
            <span className="about-kicker">{t("about.kicker")}</span>
            <h1>{info?.authorName || t("about.authorFallback")}</h1>
            <p>{info?.authorBio || info?.description || t("about.subtitle")}</p>
            <Space size={[8, 8]} wrap>
              {info?.location ? <Tag>{info.location}</Tag> : null}
              {info?.since ? (
                <Tag color="purple">
                  {t("about.since")} {info.since}
                </Tag>
              ) : null}
              {info?.authorGithub ? (
                <Button
                  size="small"
                  icon={<GithubOutlined />}
                  href={OPEN_SOURCE_URL}
                  target="_blank"
                >
                  GitHub
                </Button>
              ) : null}
            </Space>
          </div>
        </section>

        <div className="about-stats">
          <Card>
            <Statistic title={t("about.statsArticles")} value={displayStats?.articleCount ?? 0} />
          </Card>
          <Card>
            <Statistic title={t("about.statsComments")} value={displayStats?.commentCount ?? 0} />
          </Card>
          <Card>
            <Statistic title={t("about.statsDiaries")} value={displayStats?.diaryCount ?? 0} />
          </Card>
          <Card>
            <Statistic title={t("about.statsPictures")} value={displayStats?.pictureCount ?? 0} />
          </Card>
          <Card>
            <Statistic title={t("about.statsViews")} value={displayStats?.totalHeat ?? 0} />
          </Card>
          <Card>
            <Statistic title={t("about.statsUsers")} value={displayStats?.userCount ?? 0} />
          </Card>
        </div>

        <div className="about-grid">
          <Card
            title={<><MailOutlined /> {t("about.announcements")}</>}
            className="about-card"
          >
            {info?.announcements?.length ? (
              <Space direction="vertical" style={{ width: "100%" }}>
                {info.announcements.map((item) => (
                  <Alert
                    key={item.id}
                    type="info"
                    showIcon
                    message={item.content}
                    description={
                      item.createTime
                        ? new Date(item.createTime).toLocaleDateString()
                        : undefined
                    }
                  />
                ))}
              </Space>
            ) : (
              <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description={t("about.noAnnouncements")} />
            )}
          </Card>

          <Card
            title={<><ReadOutlined /> {t("about.categories")}</>}
            className="about-card"
          >
            {info?.categories?.length ? (
              <div className="about-tags">
                {info.categories.map((item) => (
                  <Tag key={item.id} color="purple">
                    {item.name} · {item.count}
                  </Tag>
                ))}
              </div>
            ) : (
              <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description={t("about.noCategories")} />
            )}
          </Card>

          <Card
            title={<><MessageOutlined /> {t("about.latestComments")}</>}
            className="about-card"
          >
            {comments.length === 0 ? (
              <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description={t("about.noComments")} />
            ) : (
              <div className="about-comments">
                {comments.map((item) => (
                  <div className="about-comment" key={item.id}>
                    <div className="about-comment-head">
                      <strong>
                        {item.isAnonymity
                          ? t("blog.commentAnonymous")
                          : item.authorName ?? t("auth.userFallback")}
                      </strong>
                      <span>
                        {item.createTime
                          ? new Date(item.createTime).toLocaleDateString()
                          : ""}
                      </span>
                    </div>
                    <Typography.Paragraph ellipsis={{ rows: 2 }} className="about-comment-text">
                      {item.commentContent}
                    </Typography.Paragraph>
                    {item.articleTitle ? (
                      <div className="about-comment-article">《{item.articleTitle}》</div>
                    ) : null}
                  </div>
                ))}
              </div>
            )}
          </Card>

          <Card
            title={<><FileTextOutlined /> {t("about.randomDiary")}</>}
            className="about-card"
          >
            {diary ? (
              <div className="about-diary">
                <h3>{diary.title || t("diary.noTitle")}</h3>
                <Space size={[6, 6]} wrap>
                  {diary.mood ? <Tag color="magenta">{diary.mood}</Tag> : null}
                  {diary.weather ? <Tag color="cyan">{diary.weather}</Tag> : null}
                  <span>
                    {diary.createTime
                      ? new Date(diary.createTime).toLocaleDateString()
                      : ""}
                  </span>
                </Space>
                <Typography.Paragraph ellipsis={{ rows: 4 }} className="about-diary-text">
                  {diary.content}
                </Typography.Paragraph>
              </div>
            ) : (
              <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description={t("about.noDiary")} />
            )}
          </Card>
        </div>

        <Card
          title={<><UserOutlined /> {t("about.authors")}</>}
          className="about-card about-authors"
        >
          {authors.length === 0 ? (
            <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} />
          ) : (
            <div className="about-author-list">
              {authors.map((author) => (
                <div className="about-author" key={author.id}>
                  <Avatar src={assetUrl(author.avatarUrl) || undefined} icon={<UserOutlined />} />
                  <div>
                    <strong>{author.nickName || author.name || t("about.authorFallback")}</strong>
                    <span>
                      {author.articleCount} {t("about.articles")}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          )}
        </Card>

        <div className="about-links">
          <Button icon={<FileTextOutlined />} href={RSS_URL} target="_blank">
            RSS
          </Button>
          <Button icon={<PictureOutlined />} href={SITEMAP_URL} target="_blank">
            Sitemap
          </Button>
          {info?.authorGithub ? (
            <Button icon={<GithubOutlined />} href={OPEN_SOURCE_URL} target="_blank">
              GitHub
            </Button>
          ) : null}
          {info?.icp ? <span className="about-icp">{info.icp}</span> : null}
        </div>
      </Spin>
    </div>
  );
}
