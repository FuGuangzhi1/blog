import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import {
  Button,
  Card,
  Divider,
  Drawer,
  Empty,
  Input,
  Modal,
  Pagination,
  Select,
  Spin,
  Tag,
  Typography,
  message,
} from "antd";
import {
  CalendarOutlined,
  FileTextOutlined,
  LinkOutlined,
  MessageOutlined,
  SendOutlined,
} from "@ant-design/icons";
import Markdown from "marked-react";
import { useI18n } from "../../i18n/I18nContext";
import { useAuth } from "../../auth/AuthContext";
import { AiSummary } from "../ai/AiSummary";
import {
  addComment,
  getArticleArchive,
  getArticleDetail,
  getArticleList,
  getArticleTypes,
  getCommentList,
  getRelatedArticles,
} from "../../services/blog";
import {
  ArchiveItem,
  ArticleDetail,
  ArticleItem,
  ArticleType,
  CommentItem,
} from "../../types/blog";
import "./blog.scss";

// 新增人：fgz
// 新增时间：2026-12-04 00:32
// 新增内容：文章页原来只有“开发中...”，现接入后端 ArticleService，展示文章列表并支持查看详情。
// 修改人：fgz
// 修改时间：2026-12-04 10:27
// 修改内容：补齐搜索、分类筛选、分页、URL 直达文章/分类，以及详情弹窗内的评论列表与匿名评论。

const PAGE_SIZE = 8;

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

export function Blog() {
  const { t } = useI18n();
  // 修改人：fgz
  // 修改时间：2026-12-04 17:45
  // 修改内容：详情请求不依赖 t。原来切换语言会重新请求详情，而后端详情接口默认增加热度，
  //           导致只切语言也会把文章热度 +1。错误文案通过 ref 取最新翻译。
  const tRef = useRef(t);
  tRef.current = t;
  const { isAuthenticated } = useAuth();
  const [searchParams, setSearchParams] = useSearchParams();
  const typeId = searchParams.get("typeId") ?? "";
  const articleId = searchParams.get("articleId") ?? "";
  const yearParam = searchParams.get("year");
  const monthParam = searchParams.get("month");
  const year = yearParam ? Number(yearParam) : undefined;
  const month = monthParam ? Number(monthParam) : undefined;

  const [loading, setLoading] = useState(false);
  const [articles, setArticles] = useState<ArticleItem[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [keyword, setKeyword] = useState("");
  const [types, setTypes] = useState<ArticleType[]>([]);
  const [archive, setArchive] = useState<ArchiveItem[]>([]);
  const [archiveOpen, setArchiveOpen] = useState(false);
  const [related, setRelated] = useState<ArticleItem[]>([]);

  const [detail, setDetail] = useState<ArticleDetail | null>(null);
  const [detailLoading, setDetailLoading] = useState(false);
  const [comments, setComments] = useState<CommentItem[]>([]);
  const [commentLoading, setCommentLoading] = useState(false);
  const [commentText, setCommentText] = useState("");
  const [commentSubmitting, setCommentSubmitting] = useState(false);

  const typeOptions = useMemo(
    () => [{ label: t("blog.allTypes"), value: "" }, ...types.map((item) => ({ label: item.name, value: item.id }))],
    [types, t]
  );

  const loadArticles = useCallback(async (): Promise<void> => {
    setLoading(true);
    try {
      const result = await getArticleList({
        page,
        size: PAGE_SIZE,
        keyword,
        typeId: typeId || undefined,
        year,
        month,
      });
      setArticles(result.items);
      setTotal(result.total);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.loadError"));
      setArticles([]);
      setTotal(0);
    } finally {
      setLoading(false);
    }
  }, [page, keyword, typeId, year, month, t]);

  useEffect(() => {
    void loadArticles();
  }, [loadArticles]);

  useEffect(() => {
    getArticleTypes()
      .then(setTypes)
      .catch(() => setTypes([]));
    getArticleArchive()
      .then(setArchive)
      .catch(() => setArchive([]));
  }, []);

  useEffect(() => {
    if (!articleId) {
      setDetail(null);
      setComments([]);
      setRelated([]);
      return;
    }

    let disposed = false;
    setDetailLoading(true);
    getArticleDetail(articleId)
      .then((result) => {
        if (!disposed) {
          setDetail(result ?? null);
        }
      })
      .catch((error) => {
        if (!disposed) {
          message.error(error instanceof Error ? error.message : tRef.current("blog.detailError"));
          setDetail(null);
        }
      })
      .finally(() => {
        if (!disposed) {
          setDetailLoading(false);
        }
      });

    getRelatedArticles(articleId, 5)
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
    getCommentList(articleId)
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
  }, [articleId]);

  const updateSearch = (updates: Record<string, string | null>): void => {
    const next = new URLSearchParams(searchParams);
    Object.entries(updates).forEach(([key, value]) => {
      if (value) {
        next.set(key, value);
      } else {
        next.delete(key);
      }
    });
    setSearchParams(next, { replace: true });
  };

  const openDetail = (id: string): void => {
    updateSearch({ articleId: id });
  };

  const closeDetail = (): void => {
    updateSearch({ articleId: null });
    setCommentText("");
    // 详情访问会让热度 +1，关闭后刷新列表展示最新热度
    void loadArticles();
  };

  const submitComment = async (): Promise<void> => {
    if (!articleId) {
      return;
    }
    if (!commentText.trim()) {
      message.warning(t("blog.commentEmpty"));
      return;
    }
    setCommentSubmitting(true);
    try {
      await addComment(articleId, commentText.trim());
      message.success(t("blog.commentSuccess"));
      setCommentText("");
      const result = await getCommentList(articleId);
      setComments(result.items);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.commentError"));
    } finally {
      setCommentSubmitting(false);
    }
  };

  return (
    <div id="blog">
      <div className="page-hero">
        <div>
          <span className="page-kicker">{t("blog.heroKicker")}</span>
          <h1>{t("nav.blog")}</h1>
          <p>{t("blog.subtitle")}</p>
        </div>
        <div className="page-hero-stat">
          <strong>{total}</strong>
          <span>{t("blog.articles")}</span>
        </div>
      </div>

      <div className="blog-toolbar">
        <Input.Search
          allowClear
          placeholder={t("blog.searchPlaceholder")}
          onSearch={(value) => {
            setKeyword(value.trim());
            setPage(1);
          }}
          className="blog-search"
        />
        <Select
          value={typeId}
          options={typeOptions}
          onChange={(value) => {
            updateSearch({ typeId: value || null, articleId: null });
            setPage(1);
          }}
          className="blog-type-select"
        />
        <Button icon={<CalendarOutlined />} onClick={() => setArchiveOpen(true)}>
          {t("blog.archive")}
        </Button>
        {year && month ? (
          <Tag
            closable
            color="purple"
            onClose={() => {
              updateSearch({ year: null, month: null });
              setPage(1);
            }}
          >
            {year}-{String(month).padStart(2, "0")}
          </Tag>
        ) : null}
        <span className="blog-total">
          {t("blog.total")} {total} {t("blog.articles")}
        </span>
      </div>

      <Spin spinning={loading}>
        {articles.length === 0 && !loading ? (
          <Empty description={t("blog.empty")} />
        ) : (
          <div className="blog-list">
            {articles.map((article) => (
              <Card
                key={article.id}
                className="blog-card"
                hoverable
                cover={
                  article.coverImg ? (
                    <img src={article.coverImg} alt={article.title ?? ""} />
                  ) : (
                    <div className="blog-cover-placeholder">
                      <FileTextOutlined />
                    </div>
                  )
                }
                onClick={() => openDetail(article.id)}
              >
                <Card.Meta
                  title={article.title ?? t("blog.noTitle")}
                  description={
                    <div className="blog-meta">
                      {article.articleTypeName ? (
                        <Tag color="blue">{article.articleTypeName}</Tag>
                      ) : null}
                      {article.author ? <span>{t("blog.author")} {article.author}</span> : null}
                      <span>{t("blog.heat")} {article.heat}</span>
                      <span>
                        {article.createTime
                          ? new Date(article.createTime).toLocaleDateString()
                          : ""}
                      </span>
                    </div>
                  }
                />
                {article.summary ? (
                  <Typography.Paragraph className="blog-summary" ellipsis={{ rows: 2 }}>
                    {stripMarkdown(article.summary)}
                  </Typography.Paragraph>
                ) : null}
              </Card>
            ))}
          </div>
        )}
      </Spin>

      {total > PAGE_SIZE ? (
        <div className="blog-pagination">
          <Pagination
            current={page}
            pageSize={PAGE_SIZE}
            total={total}
            showSizeChanger={false}
            onChange={(nextPage) => {
              setPage(nextPage);
              window.scrollTo({ top: 0, behavior: "smooth" });
            }}
          />
        </div>
      ) : null}

      <Modal
        open={Boolean(articleId)}
        title={detail?.title ?? t("blog.noTitle")}
        footer={null}
        width={880}
        centered
        className="article-modal"
        onCancel={closeDetail}
      >
        <Spin spinning={detailLoading}>
          {detail?.coverImg ? (
            <img className="detail-cover" src={detail.coverImg} alt={detail.title ?? ""} />
          ) : null}
          <div className="detail-meta">
            {detail?.articleTypeName ? <Tag color="blue">{detail.articleTypeName}</Tag> : null}
            <span>{t("blog.author")}: {detail?.author ?? "-"}</span>
            <span>{t("blog.heat")} {detail?.heat ?? 0}</span>
            <span>
              {detail?.createTime ? new Date(detail.createTime).toLocaleString() : ""}
            </span>
          </div>
          <div className="detail-content">
            <Markdown>{detail?.content ?? ""}</Markdown>
          </div>
        </Spin>

        {detail && articleId ? <AiSummary articleId={articleId} /> : null}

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
                  onClick={() => updateSearch({ articleId: item.id })}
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
                      {comment.createTime ? new Date(comment.createTime).toLocaleString() : ""}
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
      </Modal>

      <Drawer
        title={<><CalendarOutlined /> {t("blog.archive")}</>}
        open={archiveOpen}
        onClose={() => setArchiveOpen(false)}
        width={320}
      >
        {archive.length === 0 ? (
          <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} />
        ) : (
          <div className="archive-list">
            {archive.map((item) => (
              <button
                key={`${item.year}-${item.month}`}
                type="button"
                className={
                  year === item.year && month === item.month ? "active" : undefined
                }
                onClick={() => {
                  updateSearch({
                    year: String(item.year),
                    month: String(item.month),
                    articleId: null,
                  });
                  setPage(1);
                  setArchiveOpen(false);
                }}
              >
                <span>
                  {item.year}-{String(item.month).padStart(2, "0")}
                </span>
                <em>{item.count}</em>
              </button>
            ))}
          </div>
        )}
      </Drawer>
    </div>
  );
}
