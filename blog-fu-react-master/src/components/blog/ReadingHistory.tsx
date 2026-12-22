import { useCallback, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Button, Empty, List, Popconfirm, Progress, Spin, Tag, message } from "antd";
import { DeleteOutlined, HistoryOutlined } from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { getReadingHistory, removeReadingHistory } from "../../services/blog";
import { ReadingHistoryItem } from "../../types/blog";
import { usePageMeta } from "../../hooks/usePageMeta";
import "./blog.scss";

// 新增人：fgz
// 新增时间：2026-12-21 18:10
// 新增内容：阅读历史页。展示登录用户最近阅读的文章、进度与时间，支持删除记录。
export default function ReadingHistory() {
  const { t } = useI18n();
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [items, setItems] = useState<ReadingHistoryItem[]>([]);

  usePageMeta({ title: t("history.title"), description: t("history.subtitle") });

  const load = useCallback(async (): Promise<void> => {
    setLoading(true);
    try {
      const result = await getReadingHistory(1, 30);
      setItems(result.items);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("history.loadError"));
      setItems([]);
    } finally {
      setLoading(false);
    }
  }, [t]);

  useEffect(() => {
    void load();
  }, [load]);

  const handleRemove = async (articleId: string): Promise<void> => {
    try {
      await removeReadingHistory(articleId);
      setItems((current) => current.filter((item) => item.article.id !== articleId));
      message.success(t("history.removed"));
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("blog.actionError"));
    }
  };

  return (
    <div id="blog" className="history-page">
      <div className="page-hero">
        <div>
          <span className="page-kicker">{t("history.kicker")}</span>
          <h1>{t("history.title")}</h1>
          <p>{t("history.subtitle")}</p>
        </div>
        <HistoryOutlined className="history-hero-icon" />
      </div>

      <Spin spinning={loading}>
        <div className="history-card">
          {items.length === 0 && !loading ? (
            <Empty description={t("history.empty")} />
          ) : (
            <List
              dataSource={items}
              renderItem={(item) => (
                <List.Item
                  key={item.article.id}
                  actions={[
                    <Popconfirm
                      key="remove"
                      title={t("history.removeConfirm")}
                      okText={t("common.confirm")}
                      cancelText={t("common.cancel")}
                      onConfirm={() => void handleRemove(item.article.id)}
                    >
                      <Button type="text" danger icon={<DeleteOutlined />}>
                        {t("history.remove")}
                      </Button>
                    </Popconfirm>,
                  ]}
                >
                  <List.Item.Meta
                    title={
                      <button
                        type="button"
                        className="history-title"
                        onClick={() => navigate(`/blog/${item.article.id}`)}
                      >
                        {item.article.title ?? t("blog.noTitle")}
                      </button>
                    }
                    description={
                      <div className="history-meta">
                        {item.article.articleTypeName ? (
                          <Tag color="blue">{item.article.articleTypeName}</Tag>
                        ) : null}
                        <span>
                          {t("history.lastRead")}{" "}
                          {item.lastReadTime ? new Date(item.lastReadTime).toLocaleString() : "-"}
                        </span>
                      </div>
                    }
                  />
                  <div className="history-progress">
                    <Progress percent={item.progress} size="small" />
                  </div>
                </List.Item>
              )}
            />
          )}
        </div>
      </Spin>
    </div>
  );
}
