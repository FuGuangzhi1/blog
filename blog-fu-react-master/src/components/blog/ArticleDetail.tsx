import { createElement, useCallback, useEffect, useMemo, useRef, useState, type ReactNode } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import {
  Button,
  Divider,
  Empty,
  Input,
  Segmented,
  Spin,
  Tag,
  message,
} from "antd";
import {
  ArrowLeftOutlined,
  ClockCircleOutlined,
  CopyOutlined,
  DownloadOutlined,
  LikeFilled,
  LikeOutlined,
  LinkOutlined,
  MessageOutlined,
  PushpinOutlined,
  SendOutlined,
  StarFilled,
  StarOutlined,
} from "@ant-design/icons";
import Markdown from "marked-react";
import { useI18n } from "../../i18n/I18nContext";
import { useAuth } from "../../auth/AuthContext";
import { AiSummary } from "../ai/AiSummary";
import {
  addComment,
  exportArticleMarkdown,
  getArticleDetail,
  getCommentList,
  getRelatedArticles,
  saveReadingProgress,
  toggleFavorite,
  toggleLike,
} from "../../services/blog";
import { ArticleDetail as ArticleDetailType, ArticleItem, CommentItem } from "../../types/blog";
import { usePageMeta } from "../../hooks/usePageMeta";
import { stripMarkdown } from "../../utils/text";
import "./blog.scss";

// 新增人：fgz
// 新增时间：2026-12-05 16:30
// 新增内容：文章独立详情页，替代原来的 Modal 详情。URL 为 /blog/:id，
//           便于分享、收藏和搜索引擎抓取；正文、相关文章、评论与 AI 导读均保留。
// 修改人：fgz
// 修改时间：2026-12-21 18:10
// 修改内容：阅读体验升级：文章目录、阅读进度条与进度保存、代码块复制、字号调节、
//           点赞/收藏、标签展示、Markdown 导出与评论审核提示；补充 JSON-LD 等 SEO 信息。
interface TocItem {
  id: string;
  text: string;
  level: number;
}

type FontSize = "small" | "medium" | "large";

function nodeToText(node: ReactNode): string {
  if (node === null || node === undefined || typeof node === "boolean") {
    return "";
  }
  if (typeof node === "string" || typeof node === "number") {
    return String(node);
  }
  if (Array.isArray(node)) {
    return node.map(nodeToText).join("");
  }
  if (typeof node === "object" && "props" in node) {
    const props = (node as { props?: { children?: ReactNode } }).props;
    return nodeToText(props?.children);
  }
  return "";
}

function slugifyHeading(text: string): string {
  return (
    text
      .toLowerCase()
      .replace(/[^\p{L}\p{N}\s-]/gu, "")
      .trim()
      .replace(/\s+/g, "-") || "section"
  );
}

function buildToc(markdown: string): TocItem[] {
  const items: TocItem[] = [];
  let inCodeBlock = false;
  for (const rawLine of markdown.replace(/\r\n/g, "\n").split("\n")) {
    const line = rawLine.trim();
    if (line.startsWith("```")) {
      inCodeBlock = !inCodeBlock;
      continue;
    }
    if (inCodeBlock) {
      continue;
    }
    const match = line.match(/^(#{2,3})\s+(.+?)\s*#*$/);
    if (!match) {
      continue;
    }
    const level = match[1].length;
    const text = match[2]
      .replace(/!\[([^\]]*)]\([^)]*\)/g, "$1")
      .replace(/\[([^\]]*)]\([^)]*\)/g, "$1")
      .replace(/[*_`~]/g, "")
      .trim();
    if (!text) {
      continue;
    }
    items.push({ id: slugifyHeading(text), text, level });
  }
  return items;
}

export default function ArticleDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { t } = useI18n();
  const { isAuthenticated } = useAuth();
  // 修改人：fgz 修改时间：2026-12-05 16:58
  // 修改内容：详情请求不依赖 t，避免切换语言时重复请求详情并把文章热度再次 +1。
  const tRef = useRef(t);
  tRef.current = t;

  const [detail, setDetail] = useState<ArticleDetailType | null>(null);
  const [related, setRelated] = useState<ArticleItem[]>([]);
  const [comments, setComments] = useState<CommentItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [commentLoading, setCommentLoading] = useState(false);
  const [commentText, setCommentText] = useState("");
  const [commentSubmitting, setCommentSubmitting] = useState(false);
  const [liked, setLiked] = useState(false);
  const [likeCount, setLikeCount] = useState(0);
  const [favorited, setFavorited] = useState(false);
  const [favoriteCount, setFavoriteCount] = useState(0);
  const [fontSize, setFontSize] = useState<FontSize>("medium");
  const [readingProgress, setReadingProgress] = useState(0);
  const contentRef = useRef<HTMLDivElement | null>(null);
  const lastSavedProgressRef = useRef(0);

  const toc = useMemo(() => buildToc(detail?.content ?? ""), [detail?.content]);
  const readingMinutes = Math.max(1, Math.ceil((detail?.content?.length ?? 0) / 500));

  usePageMeta({
    title: detail?.title ?? t("blog.noTitle"),
    description:
      detail?.seoDescription
      || stripMarkdown(detail?.summary ?? detail?.content).slice(0, 150)
      || t("blog.subtitle"),
    type: "article",
    image: detail?.coverImg,
    publishedTime: detail?.publishTime ?? detail?.createTime,
    keywords: detail?.tags?.map((tag) => tag.name ?? "").filter(Boolean).join(","),
    jsonLd: detail
      ? {
          "@context": "https://schema.org",
          "@type": "BlogPosting",
          headline: detail.title,
          description: detail.seoDescription || stripMarkdown(detail.summary ?? detail.content).slice(0, 150),
          image: detail.coverImg,
          datePublished: detail.publishTime ?? detail.createTime,
          dateModified: detail.publishTime ?? detail.createTime,
          author: { "@type": "Person", name: detail.author ?? t("site.name") },
        }
      : null,
  });

  useEffect(() => {
    if (!id) {
      setLoading(false);
      return;
    }

    let disposed = false;
    setLoading(true);
    setDetail(null);
    setComments([]);
    setRelated([]);
    setLiked(false);
    setLikeCount(0);
    setFavorited(false);
    setFavoriteCount(0);
    setReadingProgress(0);
    lastSavedProgressRef.current = 0;

    getArticleDetail(id)
      .then((result) => {
        if (!disposed && result) {
          setDetail(result);
          setLiked(Boolean(result.isLiked));
          setLikeCount(result.likeCount ?? 0);
          setFavorited(Boolean(result.isFavorited));
          setFavoriteCount(result.favoriteCount ?? 0);
        }
      })
      .catch((error) => {
        if (!disposed) {
          message.error(
            error instanceof Error ? error.message : tRef.current("blog.detailError")
          );
        }
      })
      .finally(() => {
        if (!disposed) {
          setLoading(false);
        }
      });

    getRelatedArticles(id, 5)
      .then((result) => {
        if (!disposed) {
          setRelated(result);
        }
      })
      .catch(() => {
        if (!disposed) {
          setRelated([]);
        }
      });

    setCommentLoading(true);
    getCommentList(id)
      .then((result) => {
        if (!disposed) {
          setComments(result.items);
        }
      })
      .catch(() => {
        if (!disposed) {
          setComments([]);
        }
      })
      .finally(() => {
        if (!disposed) {
          setCommentLoading(false);
        }
      });

    return () => {
      disposed = true;
    };
  }, [id]);

  // 新增人：fgz
  // 新增时间：2026-12-21 18:10
  // 新增内容：滚动时计算正文阅读进度并更新进度条；登录用户每推进 10% 保存一次进度。
  useEffect(() => {
    if (!detail || !id) {
      return;
    }
    const handleScroll = (): void => {
      const element = contentRef.current;
      if (!element) {
        return;
      }
      const rect = element.getBoundingClientRect();
      const total = rect.height - window.innerHeight;
      const scrolled = Math.min(Math.max(-rect.top, 0), Math.max(total, 1));
      const percent = total <= 0 ? 100 : Math.round((scrolled / total) * 100);
      setReadingProgress(percent);
      if (isAuthenticated) {
        const bucket = Math.floor(percent / 10) * 10;
        if (bucket > lastSavedProgressRef.current) {
          lastSavedProgressRef.current = bucket;
          void saveReadingProgress(id, percent).catch(() => undefined);
        }
      }
    };
    handleScroll();
    window.addEventListener("scroll", handleScroll, { passive: true });
    window.addEventListener("resize", handleScroll);
    return () => {
      window.removeEventListener("scroll", handleScroll);
      window.removeEventListener("resize", handleScroll);
    };
  }, [detail, id, isAuthenticated]);

  const submitComment = async (): Promise<void> => {
    if (!id) {
      return;
    }
    if (!commentText.trim()) {
      message.warning(t("blog.commentEmpty"));
      return;
    }
    setCommentSubmitting(true);
    try {
      const result = await addComment(id, commentText.trim());
      message.success(
        result.pending ? t("blog.commentPending") : t("blog.commentSuccess")
      );
      setCommentText("");
      const list = await getCommentList(id);
      setComments(list.items);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.commentError"));
    } finally {
      setCommentSubmitting(false);
    }
  };

  const handleLike = async (): Promise<void> => {
    if (!id) {
      return;
    }
    if (!isAuthenticated) {
      message.warning(t("blog.loginToInteract"));
      return;
    }
    try {
      const result = await toggleLike(id);
      if (result) {
        setLiked(result.liked);
        setLikeCount(result.likeCount);
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.actionError"));
    }
  };

  const handleFavorite = async (): Promise<void> => {
    if (!id) {
      return;
    }
    if (!isAuthenticated) {
      message.warning(t("blog.loginToInteract"));
      return;
    }
    try {
      const result = await toggleFavorite(id);
      if (result) {
        setFavorited(result.favorited);
        setFavoriteCount(result.favoriteCount);
        message.success(
          result.favorited ? t("blog.favoriteAdded") : t("blog.favoriteRemoved")
        );
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.actionError"));
    }
  };

  const handleExport = async (): Promise<void> => {
    if (!id) {
      return;
    }
    try {
      const result = await exportArticleMarkdown(id);
      if (!result) {
        return;
      }
      const blob = new Blob([result.markdown], { type: "text/markdown;charset=utf-8" });
      const url = URL.createObjectURL(blob);
      const anchor = document.createElement("a");
      anchor.href = url;
      anchor.download = result.fileName || "article.md";
      anchor.click();
      URL.revokeObjectURL(url);
      message.success(t("blog.exportSuccess"));
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.actionError"));
    }
  };

  const copyCode = useCallback(
    async (text: string): Promise<void> => {
      try {
        if (!navigator.clipboard) {
          message.warning(tRef.current("blog.copyFailed"));
          return;
        }
        await navigator.clipboard.writeText(text);
        message.success(tRef.current("blog.copySuccess"));
      } catch {
        message.warning(tRef.current("blog.copyFailed"));
      }
    },
    []
  );

  const scrollToHeading = (headingId: string): void => {
    const element = document.getElementById(headingId);
    if (element && typeof element.scrollIntoView === "function") {
      element.scrollIntoView({ behavior: "smooth", block: "start" });
    }
  };

  // 新增人：fgz
  // 新增时间：2026-12-21 18:10
  // 新增内容：Markdown 自定义渲染：标题注入锚点 id（与目录对应），代码块带复制按钮。
  //           标题 id 直接由标题文本生成，避免渲染过程中维护可变计数器。
  const renderer = {
    heading(this: { elementId?: string }, children: ReactNode, level: 1 | 2 | 3 | 4 | 5 | 6) {
      const headingText = nodeToText(children);
      const headingId =
        level === 2 || level === 3 ? slugifyHeading(headingText) : undefined;
      return createElement(
        `h${level}`,
        {
          id: headingId,
          key: headingId ? `${headingId}-${this?.elementId ?? ""}` : `h-${level}-${this?.elementId ?? ""}`,
        },
        children
      );
    },
    code(this: { elementId?: string }, code: ReactNode, lang: string | undefined) {
      const text = nodeToText(code);
      return (
        <div className="code-block" key={`code-${this?.elementId ?? text.slice(0, 16)}`}>
          <div className="code-block-bar">
            <span>{lang || "text"}</span>
            <button
              type="button"
              className="code-copy-btn"
              onClick={() => void copyCode(text)}
            >
              <CopyOutlined /> {t("blog.copyCode")}
            </button>
          </div>
          <pre>
            <code className={lang ? `language-${lang}` : undefined}>{code}</code>
          </pre>
        </div>
      );
    },
  };

  return (
    <div id="blog">
      <div className="reading-progress" aria-hidden="true">
        <span style={{ width: `${readingProgress}%` }} />
      </div>
      <div className="article-modal article-detail-page">
        <Button
          type="text"
          icon={<ArrowLeftOutlined />}
          onClick={() => navigate("/blog")}
          className="detail-back"
        >
          {t("blog.backToList")}
        </Button>

        <Spin spinning={loading}>
          {!loading && !detail ? (
            <Empty description={t("blog.detailError")} />
          ) : null}

          {detail ? (
            <>
              <h1 className="detail-title">{detail.title ?? t("blog.noTitle")}</h1>
              {detail.coverImg ? (
                <img
                  className="detail-cover"
                  src={detail.coverImg}
                  alt={detail.title ?? ""}
                />
              ) : null}
              <div className="detail-meta">
                {detail.isPinned ? (
                  <Tag color="gold" icon={<PushpinOutlined />}>
                    {t("blog.pinned")}
                  </Tag>
                ) : null}
                {detail.articleTypeName ? (
                  <Tag color="blue">{detail.articleTypeName}</Tag>
                ) : null}
                <span>
                  {t("blog.author")}: {detail.author ?? "-"}
                </span>
                <span>
                  {t("blog.heat")} {detail.heat ?? 0}
                </span>
                <span>
                  <ClockCircleOutlined /> {t("blog.readingTime", undefined, { minutes: readingMinutes })}
                </span>
                <span>
                  {detail.publishTime || detail.createTime
                    ? new Date(detail.publishTime ?? detail.createTime ?? "").toLocaleString()
                    : ""}
                </span>
              </div>

              {detail.tags && detail.tags.length > 0 ? (
                <div className="detail-tags">
                  {detail.tags.map((tag) => (
                    <Tag
                      key={tag.id}
                      color={tag.color || undefined}
                      className="detail-tag"
                      onClick={() => navigate(`/blog?tagId=${tag.id}`)}
                    >
                      #{tag.name}
                    </Tag>
                  ))}
                </div>
              ) : null}

              <div className="detail-actions">
                <Button
                  type={liked ? "primary" : "default"}
                  icon={liked ? <LikeFilled /> : <LikeOutlined />}
                  onClick={() => void handleLike()}
                >
                  {t("blog.like")} {likeCount}
                </Button>
                <Button
                  type={favorited ? "primary" : "default"}
                  icon={favorited ? <StarFilled /> : <StarOutlined />}
                  onClick={() => void handleFavorite()}
                >
                  {t("blog.favorite")} {favoriteCount}
                </Button>
                <Button
                  icon={<DownloadOutlined />}
                  onClick={() => void handleExport()}
                >
                  {t("blog.exportMarkdown")}
                </Button>
                <div className="detail-font-tool">
                  <span>{t("blog.fontSize")}</span>
                  <Segmented
                    size="small"
                    value={fontSize}
                    onChange={(value) => setFontSize(value as FontSize)}
                    options={[
                      { label: t("blog.fontSmall"), value: "small" },
                      { label: t("blog.fontMedium"), value: "medium" },
                      { label: t("blog.fontLarge"), value: "large" },
                    ]}
                  />
                </div>
              </div>

              <div className="detail-layout">
                <div
                  ref={contentRef}
                  className={`detail-content detail-font-${fontSize}`}
                >
                  <Markdown value={detail.content ?? ""} renderer={renderer} />
                </div>
                {toc.length > 1 ? (
                  <aside className="detail-toc" aria-label={t("blog.toc")}>
                    <strong>{t("blog.toc")}</strong>
                    <nav>
                      {toc.map((item) => (
                        <button
                          key={item.id}
                          type="button"
                          className={`detail-toc-item level-${item.level}`}
                          onClick={() => scrollToHeading(item.id)}
                        >
                          {item.text}
                        </button>
                      ))}
                    </nav>
                  </aside>
                ) : null}
              </div>
            </>
          ) : null}
        </Spin>

        {detail && id ? <AiSummary articleId={id} /> : null}

        {related.length > 0 ? (
          <div className="related-articles">
            <Divider titlePlacement="left">
              <LinkOutlined /> {t("blog.related")}
            </Divider>
            <div className="related-list">
              {related.map((item) => (
                <button
                  key={item.id}
                  type="button"
                  onClick={() => navigate(`/blog/${item.id}`)}
                >
                  <span>{item.title || t("blog.noTitle")}</span>
                  <em>
                    {item.heat} {t("blog.heat")}
                  </em>
                </button>
              ))}
            </div>
          </div>
        ) : null}

        <Divider titlePlacement="left">
          <MessageOutlined /> {t("blog.commentsTitle")} ({comments.length})
        </Divider>

        <Spin spinning={commentLoading}>
          {comments.length === 0 ? (
            <Empty
              image={Empty.PRESENTED_IMAGE_SIMPLE}
              description={t("blog.noComments")}
            />
          ) : (
            <div className="comment-list">
              {comments.map((comment) => (
                <div className="comment-item" key={comment.id}>
                  <div className="comment-head">
                    <strong>
                      {comment.isAnonymity
                        ? t("blog.commentAnonymous")
                        : comment.authorName ?? t("auth.userFallback")}
                    </strong>
                    <span>
                      {comment.createTime
                        ? new Date(comment.createTime).toLocaleString()
                        : ""}
                    </span>
                  </div>
                  <p>{comment.commentContent}</p>
                </div>
              ))}
            </div>
          )}
        </Spin>

        <div className="comment-form">
          {!isAuthenticated ? (
            <div className="comment-anonymous-hint">
              {t("blog.anonymousHint")} <Link to="/login">{t("blog.goLogin")}</Link>
            </div>
          ) : null}
          <Input.TextArea
            rows={3}
            maxLength={500}
            showCount
            value={commentText}
            placeholder={t("blog.commentPlaceholder")}
            onChange={(event) => setCommentText(event.target.value)}
          />
          <div className="comment-actions">
            <Button
              type="primary"
              icon={<SendOutlined />}
              loading={commentSubmitting}
              onClick={() => void submitComment()}
            >
              {t("blog.commentSubmit")}
            </Button>
          </div>
        </div>
      </div>
    </div>
  );
}
