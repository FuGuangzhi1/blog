import { useCallback, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import {
  Button,
  Empty,
  Input,
  Popconfirm,
  Space,
  Table,
  Tag,
  Typography,
  message,
} from "antd";
import type { ColumnsType } from "antd/es/table";
import {
  DeleteOutlined,
  EditOutlined,
  FileTextOutlined,
  PlusOutlined,
} from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { useAuth } from "../../auth/AuthContext";
import { getArticleList, removeArticle } from "../../services/blog";
import { ArticleItem } from "../../types/blog";
import "./creation.scss";

// 修改人：fgz
// 修改时间：2026-12-04 10:21
// 修改内容：原“创作”页只有占位文案，现改为创作中心：文章列表、搜索、分页、编辑与删除入口。
export default function Creation() {
  const { t } = useI18n();
  const { user } = useAuth();
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [articles, setArticles] = useState<ArticleItem[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [keyword, setKeyword] = useState("");

  const load = useCallback(
    async (nextPage = page, nextSize = pageSize, nextKeyword = keyword): Promise<void> => {
      setLoading(true);
      try {
        // 修改人：fgz
        // 修改时间：2026-12-04 17:45
        // 修改内容：按当前登录用户过滤，创作中心只展示“我的文章”。
        //           原实现不传 authorId，任何登录用户都会看到全站文章并出现编辑/删除入口。
        const result = await getArticleList({
          page: nextPage,
          size: nextSize,
          keyword: nextKeyword,
          authorId: user?.id,
        });
        setArticles(result.items);
        setTotal(result.total);
      } catch (error) {
        message.error(error instanceof Error ? error.message : t("creation.loadError"));
        setArticles([]);
        setTotal(0);
      } finally {
        setLoading(false);
      }
    },
    [page, pageSize, keyword, t, user?.id]
  );

  useEffect(() => {
    void load();
  }, [load]);

  const handleDelete = async (id: string): Promise<void> => {
    try {
      await removeArticle(id);
      message.success(t("creation.deleteSuccess"));
      const nextPage = articles.length === 1 && page > 1 ? page - 1 : page;
      setPage(nextPage);
      await load(nextPage);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("creation.loadError"));
    }
  };

  const columns: ColumnsType<ArticleItem> = [
    {
      title: t("creation.colTitle"),
      dataIndex: "title",
      key: "title",
      render: (_, record) => (
        <div className="creation-title-cell">
          {record.coverImg ? (
            <img src={record.coverImg} alt="" className="creation-cover" />
          ) : (
            <span className="creation-cover creation-cover-empty">
              <FileTextOutlined />
            </span>
          )}
          <Typography.Text strong ellipsis={{ tooltip: record.title }}>
            {record.title ?? t("blog.noTitle")}
          </Typography.Text>
        </div>
      ),
    },
    {
      title: t("creation.colType"),
      dataIndex: "articleTypeName",
      key: "articleTypeName",
      width: 120,
      render: (value?: string) => (value ? <Tag color="blue">{value}</Tag> : "-"),
    },
    {
      title: t("creation.colHeat"),
      dataIndex: "heat",
      key: "heat",
      width: 100,
      render: (value: number) => value ?? 0,
    },
    {
      title: t("creation.colTime"),
      dataIndex: "createTime",
      key: "createTime",
      width: 180,
      render: (value?: string) => (value ? new Date(value).toLocaleString() : "-"),
    },
    {
      title: t("creation.colActions"),
      key: "actions",
      width: 160,
      render: (_, record) => (
        <Space size="small">
          <Button
            type="link"
            size="small"
            icon={<EditOutlined />}
            onClick={() => navigate(`/creation/edit/${record.id}`)}
          >
            {t("creation.edit")}
          </Button>
          <Popconfirm
            title={t("creation.deleteConfirm")}
            okText={t("common.confirm")}
            cancelText={t("common.cancel")}
            onConfirm={() => void handleDelete(record.id)}
          >
            <Button type="link" size="small" danger icon={<DeleteOutlined />}>
              {t("creation.delete")}
            </Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <div id="creation">
      <div className="page-hero">
        <div>
          <span className="page-kicker">{t("creation.kicker")}</span>
          <h1>{t("creation.title")}</h1>
          <p>{t("creation.subtitle")}</p>
        </div>
        <Button
          type="primary"
          size="large"
          className="creation-create"
          icon={<PlusOutlined />}
          onClick={() => navigate("/creation/new")}
        >
          {t("creation.new")}
        </Button>
      </div>

      <div className="creation-toolbar">
        <Input.Search
          allowClear
          className="creation-search"
          placeholder={t("creation.searchPlaceholder")}
          onSearch={(value) => {
            setKeyword(value.trim());
            setPage(1);
          }}
        />
        <span className="creation-total">
          {t("creation.total")} {total} {t("creation.articles")}
        </span>
      </div>

      <div className="creation-table-card">
        <Table<ArticleItem>
          rowKey="id"
          columns={columns}
          dataSource={articles}
          loading={loading}
          scroll={{ x: 760 }}
          locale={{
            emptyText: (
              <Empty description={t("creation.empty")}>
                <Button type="primary" onClick={() => navigate("/creation/new")}>
                  {t("creation.new")}
                </Button>
              </Empty>
            ),
          }}
          pagination={{
            current: page,
            pageSize,
            total,
            showSizeChanger: true,
            pageSizeOptions: [10, 20, 50],
            onChange: (nextPage, nextSize) => {
              setPage(nextPage);
              setPageSize(nextSize);
            },
          }}
        />
      </div>
    </div>
  );
}
