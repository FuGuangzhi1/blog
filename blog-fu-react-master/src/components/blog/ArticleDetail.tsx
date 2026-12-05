import { useEffect, useRef, useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import {
  Button,
  Divider,
  Empty,
  Input,
  Spin,
  Tag,
  message,
} from "antd";
import {
  ArrowLeftOutlined,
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
  getArticleDetail,
  getCommentList,
  getRelatedArticles,
} from "../../services/blog";
import { ArticleDetail as ArticleDetailType, ArticleItem, CommentItem } from "../../types/blog";
import { usePageMeta } from "../../hooks/usePageMeta";
import { stripMarkdown } from "../../utils/text";
import "./blog.scss";

// 新增人：fgz
// 新增时间：2026-12-05 16:30
// 新增内容：文章独立详情页，替代原来的 Modal 详情。URL 为 /blog/:id，
//           便于分享、收藏和搜索引擎抓取；正文、相关文章、评论与 AI 导读均保留。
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

  usePageMeta({
    title: detail?.title ?? t("blog.noTitle"),
    description:
      stripMarkdown(detail?.summary ?? detail?.content).slice(0, 150)
      || t("blog.subtitle"),
    type: "article",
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

    getArticleDetail(id)
      .then((result) => {
        if (!disposed) {
          setDetail(result ?? null);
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
      await addComment(id, commentText.trim());
      message.success(t("blog.commentSuccess"));
      setCommentText("");
      const result = await getCommentList(id);
      setComments(result.items);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.commentError"));
    } finally {
      setCommentSubmitting(false);
    }
  };

  return (
    <div id="blog">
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
                  {detail.createTime
                    ? new Date(detail.createTime).toLocaleString()
                    : ""}
                </span>
              </div>
              <div className="detail-content">
                <Markdown>{detail.content ?? ""}</Markdown>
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
