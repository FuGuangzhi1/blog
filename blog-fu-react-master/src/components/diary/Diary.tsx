import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import {
  Button,
  Card,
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
import { CalendarOutlined, CloudOutlined, SmileOutlined } from "@ant-design/icons";
import Markdown from "marked-react";
import { useI18n } from "../../i18n/I18nContext";
import { usePageMeta } from "../../hooks/usePageMeta";
import { ArchiveItem, DiaryItem, DiaryOptions } from "../../types/blog";
import {
  getDiaryArchive,
  getDiaryDetail,
  getDiaryList,
  getDiaryOptions,
} from "../../services/site";
import "./diary.scss";

// 新增人：fgz
// 新增时间：2026-12-04 11:25
// 新增内容：公开日记页。支持关键字、心情、天气、年月筛选，点击查看 Markdown 详情。
const PAGE_SIZE = 10;

export default function Diary() {
  const { t } = useI18n();
  usePageMeta({ title: t("diary.title"), description: t("diary.subtitle") });
  // 修改人：fgz 修改时间：2026-12-05 16:45
  // 修改内容：列表请求增加序号并移除 t 依赖，快速翻页/切语言时不会用旧响应覆盖新数据。
  const tRef = useRef(t);
  tRef.current = t;
  const requestIdRef = useRef(0);
  const [items, setItems] = useState<DiaryItem[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [keyword, setKeyword] = useState("");
  const [mood, setMood] = useState("");
  const [weather, setWeather] = useState("");
  const [year, setYear] = useState<number | undefined>();
  const [month, setMonth] = useState<number | undefined>();
  const [options, setOptions] = useState<DiaryOptions>({ moods: [], weathers: [] });
  const [archive, setArchive] = useState<ArchiveItem[]>([]);
  const [loading, setLoading] = useState(false);
  const [detail, setDetail] = useState<DiaryItem | null>(null);
  const [detailLoading, setDetailLoading] = useState(false);

  const load = useCallback(async (): Promise<void> => {
    const requestId = ++requestIdRef.current;
    setLoading(true);
    try {
      const result = await getDiaryList({
        page,
        size: PAGE_SIZE,
        keyword: keyword || undefined,
        mood: mood || undefined,
        weather: weather || undefined,
        year,
        month,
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
        error instanceof Error ? error.message : tRef.current("diary.loadError")
      );
      setItems([]);
      setTotal(0);
    } finally {
      if (requestId === requestIdRef.current) {
        setLoading(false);
      }
    }
  }, [page, keyword, mood, weather, year, month]);

  useEffect(() => {
    void load();
  }, [load]);

  useEffect(() => {
    getDiaryOptions().then(setOptions).catch(() => setOptions({ moods: [], weathers: [] }));
    getDiaryArchive().then(setArchive).catch(() => setArchive([]));
  }, []);

  const moodOptions = useMemo(
    () => [
      { label: t("diary.allMoods"), value: "" },
      ...options.moods.map((item) => ({ label: item, value: item })),
    ],
    [options.moods, t]
  );
  const weatherOptions = useMemo(
    () => [
      { label: t("diary.allWeathers"), value: "" },
      ...options.weathers.map((item) => ({ label: item, value: item })),
    ],
    [options.weathers, t]
  );

  const openDetail = async (id: string): Promise<void> => {
    setDetailLoading(true);
    try {
      const result = await getDiaryDetail(id);
      setDetail(result ?? null);
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("diary.detailError"));
      setDetail(null);
    } finally {
      setDetailLoading(false);
    }
  };

  const selectArchive = (item: ArchiveItem): void => {
    setYear(item.year);
    setMonth(item.month);
    setPage(1);
  };

  const clearFilters = (): void => {
    setKeyword("");
    setMood("");
    setWeather("");
    setYear(undefined);
    setMonth(undefined);
    setPage(1);
  };

  const archiveActive = year !== undefined && month !== undefined;

  return (
    <div id="diary">
      <div className="diary-hero">
        <span className="diary-kicker">{t("diary.kicker")}</span>
        <h1>{t("diary.title")}</h1>
        <p>{t("diary.subtitle")}</p>
      </div>

      <div className="diary-layout">
        <div className="diary-main">
          <div className="diary-toolbar">
            <Input.Search
              allowClear
              className="diary-search"
              placeholder={t("diary.searchPlaceholder")}
              onSearch={(value) => {
                setKeyword(value.trim());
                setPage(1);
              }}
            />
            <Select
              value={mood}
              options={moodOptions}
              onChange={(value) => {
                setMood(value);
                setPage(1);
              }}
            />
            <Select
              value={weather}
              options={weatherOptions}
              onChange={(value) => {
                setWeather(value);
                setPage(1);
              }}
            />
            {archiveActive ? (
              <Tag
                closable
                color="purple"
                onClose={() => {
                  setYear(undefined);
                  setMonth(undefined);
                }}
              >
                {year}-{String(month).padStart(2, "0")}
              </Tag>
            ) : null}
            <Button type="link" onClick={clearFilters}>
              {t("diary.clear")}
            </Button>
          </div>

          <Spin spinning={loading}>
            {items.length === 0 && !loading ? (
              <Empty description={t("diary.empty")} />
            ) : (
              <div className="diary-list">
                {items.map((item) => (
                  <Card
                    key={item.id}
                    className="diary-card"
                    hoverable
                    onClick={() => void openDetail(item.id)}
                  >
                    <div className="diary-card-head">
                      <h3>{item.title || t("diary.noTitle")}</h3>
                      <span className="diary-date">
                        {item.createTime ? new Date(item.createTime).toLocaleDateString() : ""}
                      </span>
                    </div>
                    <div className="diary-meta">
                      {item.mood ? (
                        <Tag icon={<SmileOutlined />} color="magenta">
                          {item.mood}
                        </Tag>
                      ) : null}
                      {item.weather ? (
                        <Tag icon={<CloudOutlined />} color="cyan">
                          {item.weather}
                        </Tag>
                      ) : null}
                    </div>
                    <Typography.Paragraph
                      className="diary-summary"
                      ellipsis={{ rows: 3 }}
                    >
                      {item.content ?? ""}
                    </Typography.Paragraph>
                  </Card>
                ))}
              </div>
            )}
          </Spin>

          {total > PAGE_SIZE ? (
            <div className="diary-pagination">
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

        <aside className="diary-side">
          <Card title={<><CalendarOutlined /> {t("diary.archive")}</>} className="diary-side-card">
            {archive.length === 0 ? (
              <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} />
            ) : (
              <div className="diary-archive-list">
                {archive.map((item) => (
                  <button
                    key={`${item.year}-${item.month}`}
                    type="button"
                    className={
                      year === item.year && month === item.month ? "active" : undefined
                    }
                    onClick={() => selectArchive(item)}
                  >
                    <span>
                      {item.year}-{String(item.month).padStart(2, "0")}
                    </span>
                    <em>{item.count}</em>
                  </button>
                ))}
              </div>
            )}
          </Card>
          <Card title={<><SmileOutlined /> {t("diary.moodCloud")}</>} className="diary-side-card">
            <div className="diary-tags">
              {options.moods.length === 0 ? (
                <span className="diary-tag-empty">{t("diary.noMoods")}</span>
              ) : (
                options.moods.map((item) => (
                  <Tag
                    key={item}
                    color={mood === item ? "purple" : undefined}
                    onClick={() => {
                      setMood(item);
                      setPage(1);
                    }}
                  >
                    {item}
                  </Tag>
                ))
              )}
            </div>
          </Card>
        </aside>
      </div>

      <Modal
        open={detail !== null}
        title={detail?.title || t("diary.noTitle")}
        footer={null}
        width={760}
        onCancel={() => setDetail(null)}
      >
        <Spin spinning={detailLoading}>
          <div className="diary-detail-meta">
            {detail?.mood ? <Tag color="magenta">{detail.mood}</Tag> : null}
            {detail?.weather ? <Tag color="cyan">{detail.weather}</Tag> : null}
            <span>
              {detail?.createTime ? new Date(detail.createTime).toLocaleString() : ""}
            </span>
          </div>
          <div className="diary-detail-content">
            <Markdown>{detail?.content ?? ""}</Markdown>
          </div>
        </Spin>
      </Modal>
    </div>
  );
}
