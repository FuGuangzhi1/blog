import { useCallback, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Button, Card, Empty, Pagination, Spin, Tag, Typography, message } from "antd";
import { StarFilled } from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { getFavoriteArticles, toggleFavorite } from "../../services/blog";
import { ArticleItem } from "../../types/blog";
import { usePageMeta } from "../../hooks/usePageMeta";
import { stripMarkdown } from "../../utils/text";
import "./blog.scss";

// 新增人：fgz
// 新增时间：2026-12-21 18:10
// 新增内容：我的收藏页。展示登录用户收藏的文章，支持直接取消收藏与分页。
const PAGE_SIZE = 8;

export default function Favorites() {
  const { t } = useI18n();
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [articles, setArticles] = useState<ArticleItem[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);

  usePageMeta({ title: t("favorites.title"), description: t("favorites.subtitle") });

  const load = useCallback(async (nextPage: number): Promise<void> => {
    setLoading(true);
    try {
      const result = await getFavoriteArticles(nextPage, PAGE_SIZE);
      setArticles(result.items);
      setTotal(result.total);
      setPage(nextPage);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("favorites.loadError"));
      setArticles([]);
      setTotal(0);
    } finally {
      setLoading(false);
    }
  }, [t]);

  useEffect(() => {
    void load(1);
  }, [load]);

  const removeFavorite = async (id: string): Promise<void> => {
    try {
      await toggleFavorite(id);
      const nextPage = articles.length === 1 && page > 1 ? page - 1 : page;
      await load(nextPage);
      message.success(t("favorites.removed"));
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.actionError"));
    }
  };

  return (
    <div id="blog" className="favorites-page">
      <div className="page-hero">
        <div>
          <span className="page-kicker">{t("favorites.kicker")}</span>
          <h1>{t("favorites.title")}</h1>
          <p>{t("favorites.subtitle")}</p>
        </div>
        <div className="page-hero-stat">
          <strong>{total}</strong>
          <span>{t("blog.articles")}</span>
        </div>
      </div>

      <Spin spinning={loading}>
        {articles.length === 0 && !loading ? (
          <Empty description={t("favorites.empty")} />
        ) : (
          <div className="blog-list">
            {articles.map((article) => (
              <Card
                key={article.id}
                className="blog-card"
                hoverable
                onClick={() => navigate(`/blog/${article.id}`)}
              >
                <Card.Meta
                  title={article.title ?? t("blog.noTitle")}
                  description={
                    <div className="blog-meta">
                      {article.articleTypeName ? (
                        <Tag color="blue">{article.articleTypeName}</Tag>
                      ) : null}
                      <span>
                        {t("blog.heat")} {article.heat}
                      </span>
                    </div>
                  }
                />
                {article.summary ? (
                  <Typography.Paragraph className="blog-summary" ellipsis={{ rows: 2 }}>
                    {stripMarkdown(article.summary)}
                  </Typography.Paragraph>
                ) : null}
                <div className="favorite-actions">
                  <Button
                    size="small"
                    icon={<StarFilled />}
                    onClick={(event) => {
                      event.stopPropagation();
                      void removeFavorite(article.id);
                    }}
                  >
                    {t("favorites.remove")}
                  </Button>
                </div>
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
            onChange={(nextPage) => void load(nextPage)}
          />
        </div>
      ) : null}
    </div>
  );
}
