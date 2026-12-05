import { useCallback, useEffect, useRef, useState } from "react";
import { Card, Empty, Image, Input, Pagination, Spin, Typography, message } from "antd";
import { PictureOutlined } from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { usePageMeta } from "../../hooks/usePageMeta";
import { PictureItem } from "../../types/blog";
import { getPictures } from "../../services/site";
import { assetUrl } from "../../config/APIURL";
import "./gallery.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:25
// 新增内容：公开相册页。图片来自后台“珍藏 - 图片”，支持搜索与大图预览。
const PAGE_SIZE = 24;

export default function Gallery() {
  const { t } = useI18n();
  usePageMeta({ title: t("gallery.title"), description: t("gallery.subtitle") });
  // 修改人：fgz 修改时间：2026-12-05 16:45
  // 修改内容：列表请求增加序号并移除 t 依赖，避免快速翻页时旧响应覆盖新结果。
  const tRef = useRef(t);
  tRef.current = t;
  const requestIdRef = useRef(0);
  const [items, setItems] = useState<PictureItem[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [keyword, setKeyword] = useState("");
  const [loading, setLoading] = useState(false);

  const load = useCallback(async (): Promise<void> => {
    const requestId = ++requestIdRef.current;
    setLoading(true);
    try {
      const result = await getPictures({
        page,
        size: PAGE_SIZE,
        keyword: keyword || undefined,
      });
      if (requestId !== requestIdRef.current) {
        return;
      }
      setItems(result.items);
      setTotal(result.total);
    } catch (error) {
      if (requestId !== requestIdRef.current) {
        return;
      }
      message.error(
        error instanceof Error ? error.message : tRef.current("gallery.loadError")
      );
      setItems([]);
      setTotal(0);
    } finally {
      if (requestId === requestIdRef.current) {
        setLoading(false);
      }
    }
  }, [page, keyword]);

  useEffect(() => {
    void load();
  }, [load]);

  return (
    <div id="gallery">
      <div className="gallery-hero">
        <span className="gallery-kicker">{t("gallery.kicker")}</span>
        <h1>{t("gallery.title")}</h1>
        <p>{t("gallery.subtitle")}</p>
      </div>

      <div className="gallery-toolbar">
        <Input.Search
          allowClear
          className="gallery-search"
          placeholder={t("gallery.searchPlaceholder")}
          onSearch={(value) => {
            setKeyword(value.trim());
            setPage(1);
          }}
        />
        <span className="gallery-total">
          {t("gallery.total")} {total} {t("gallery.pictures")}
        </span>
      </div>

      <Spin spinning={loading}>
        {items.length === 0 && !loading ? (
          <Empty description={t("gallery.empty")} />
        ) : (
          <Image.PreviewGroup>
            <div className="gallery-grid">
              {items.map((item) => (
                <Card
                  key={item.id}
                  className="gallery-card"
                  hoverable
                  cover={
                    <Image
                      src={assetUrl(item.url)}
                      alt={item.fileName ?? ""}
                      loading="lazy"
                      className="gallery-image"
                    />
                  }
                >
                  <Card.Meta
                    avatar={<PictureOutlined />}
                    title={
                      <Typography.Text ellipsis>
                        {item.fileName || t("gallery.noName")}
                      </Typography.Text>
                    }
                    description={
                      item.createTime
                        ? new Date(item.createTime).toLocaleDateString()
                        : undefined
                    }
                  />
                </Card>
              ))}
            </div>
          </Image.PreviewGroup>
        )}
      </Spin>

      {total > PAGE_SIZE ? (
        <div className="gallery-pagination">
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
    </div>
  );
}
