import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import {
  Button,
  Card,
  Drawer,
  Empty,
  Input,
  Pagination,
  Select,
  Spin,
  Tag,
  Typography,
  message,
} from "antd";
import { CalendarOutlined, FileTextOutlined, PushpinOutlined } from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import {
  getArticleArchive,
  getArticleList,
  getArticleTypes,
  getTagList,
} from "../../services/blog";
import { ArchiveItem, ArticleItem, ArticleType, TagItem } from "../../types/blog";
import { stripMarkdown } from "../../utils/text";
import { usePageMeta } from "../../hooks/usePageMeta";
import "./blog.scss";

// 新增人：fgz
// 新增时间：2026-12-04 00:32
// 新增内容：文章页原来只有“开发中...”，现接入后端 ArticleService，展示文章列表并支持查看详情。
// 修改人：fgz
// 修改时间：2026-12-05 16:35
// 修改内容：1) 文章详情从 Modal 拆到独立路由 /blog/:id，列表点击直接跳转；
//           2) 列表请求增加请求序号，快速翻页/切筛选时丢弃过期响应；
//           3) 错误文案通过 tRef 读取，语言切换不再触发重复列表请求。

const PAGE_SIZE = 8;

export function Blog() {
  const { t } = useI18n();
  const tRef = useRef(t);
  tRef.current = t;

  const navigate = useNavigate();
  const [searchParams, setSearchParams] = useSearchParams();
  const typeId = searchParams.get("typeId") ?? "";
  const tagId = searchParams.get("tagId") ?? "";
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
  const [tags, setTags] = useState<TagItem[]>([]);
  const [archive, setArchive] = useState<ArchiveItem[]>([]);
  const [archiveOpen, setArchiveOpen] = useState(false);

  usePageMeta({
    title: t("nav.blog"),
    description: t("blog.subtitle"),
  });

  const typeOptions = useMemo(
    () => [
      { label: t("blog.allTypes"), value: "" },
      ...types.map((item) => ({ label: item.name, value: item.id })),
    ],
    [types, t]
  );

  const requestIdRef = useRef(0);

  const loadArticles = useCallback(async (): Promise<void> => {
    const requestId = ++requestIdRef.current;
    setLoading(true);
    try {
      const result = await getArticleList({
        page,
        size: PAGE_SIZE,
        keyword,
        typeId: typeId || undefined,
        tagId: tagId || undefined,
        year,
        month,
      });
      if (requestId !== requestIdRef.current) {
        return;
      }
      setArticles(result.items);
      setTotal(result.total);
    } catch (error) {
      if (requestId !== requestIdRef.current) {
        return;
      }
      message.error(
        error instanceof Error ? error.message : tRef.current("blog.loadError")
      );
      setArticles([]);
      setTotal(0);
    } finally {
      if (requestId === requestIdRef.current) {
        setLoading(false);
      }
    }
  }, [page, keyword, typeId, tagId, year, month]);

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
    getTagList()
      .then(setTags)
      .catch(() => setTags([]));
  }, []);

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
    navigate(`/blog/${id}`);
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
            updateSearch({ typeId: value || null });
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

      {tags.length > 0 ? (
        <div className="blog-tag-filter" aria-label={t("blog.tagFilter")}>
          <Tag
            className="blog-tag-chip"
            color={!tagId ? "blue" : undefined}
            onClick={() => {
              updateSearch({ tagId: null });
              setPage(1);
            }}
          >
            {t("blog.allTags")}
          </Tag>
          {tags
            .filter((tag) => (tag.articleCount ?? 0) > 0)
            .map((tag) => (
              <Tag
                key={tag.id}
                className="blog-tag-chip"
                color={tagId === tag.id ? "blue" : undefined}
                onClick={() => {
                  updateSearch({ tagId: tagId === tag.id ? null : tag.id });
                  setPage(1);
                }}
              >
                #{tag.name} ({tag.articleCount ?? 0})
              </Tag>
            ))}
        </div>
      ) : null}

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
                      {article.isPinned ? (
                        <Tag color="gold" icon={<PushpinOutlined />}>
                          {t("blog.pinned")}
                        </Tag>
                      ) : null}
                      {article.articleTypeName ? (
                        <Tag color="blue">{article.articleTypeName}</Tag>
                      ) : null}
                      {article.author ? (
                        <span>
                          {t("blog.author")} {article.author}
                        </span>
                      ) : null}
                      <span>
                        {t("blog.heat")} {article.heat}
                      </span>
                      <span>
                        {article.createTime
                          ? new Date(article.createTime).toLocaleDateString()
                          : ""}
                      </span>
                    </div>
                  }
                />
                {article.snippet || article.summary ? (
                  <Typography.Paragraph className="blog-summary" ellipsis={{ rows: 2 }}>
                    {stripMarkdown(article.snippet || article.summary)}
                  </Typography.Paragraph>
                ) : null}
                {article.tags && article.tags.length > 0 ? (
                  <div className="blog-card-tags">
                    {article.tags.slice(0, 4).map((tag) => (
                      <Tag
                        key={tag.id}
                        color={tag.color || undefined}
                        onClick={(event) => {
                          event.stopPropagation();
                          updateSearch({ tagId: tag.id });
                          setPage(1);
                        }}
                      >
                        #{tag.name}
                      </Tag>
                    ))}
                  </div>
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

      <Drawer
        title={
          <>
            <CalendarOutlined /> {t("blog.archive")}
          </>
        }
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
