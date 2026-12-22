import { useCallback, useEffect, useMemo, useRef, useState, type ChangeEvent } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Alert, Button, Input, Modal, Select, Space, Spin, Switch, Tag, message } from "antd";
import {
  ArrowLeftOutlined,
  ExportOutlined,
  ImportOutlined,
  PictureOutlined,
  RobotOutlined,
  SaveOutlined,
} from "@ant-design/icons";
import { MdEditor } from "md-editor-rt";
import "md-editor-rt/lib/style.css";
import { useI18n } from "../../i18n/I18nContext";
import { useTheme } from "../../theme/ThemeContext";
import {
  addArticle,
  editArticle,
  exportArticleMarkdown,
  generateAiContent,
  getArticleDetail,
  getArticleTypes,
  getTagList,
  importArticleMarkdown,
} from "../../services/blog";
import { ArticleType, TagItem } from "../../types/blog";
import "./creation.scss";

// 新增人：fgz
// 新增时间：2026-12-04 10:24
// 新增内容：Markdown 写文章 / 编辑文章页。支持标题、分类、封面地址与正文编辑，
//           新建走 addArticle，编辑走 editArticle，并带有未保存提醒。
// 修改人：fgz
// 修改时间：2026-12-04 11:10
// 修改内容：适配 md-editor-rt 7（具名导出 + value 属性），并让编辑器跟随全站深色主题。
// 修改人：fgz
// 修改时间：2026-12-21 18:10
// 修改内容：新增草稿/发布/定时发布、置顶、标签、摘要与 SEO 描述；支持 AI 生成摘要/SEO/标签、
//           Markdown 导入导出与定时发布时间选择。
function toLocalInput(value?: string): string {
  if (!value) {
    return "";
  }
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return "";
  }
  const pad = (num: number): string => String(num).padStart(2, "0");
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
}

function triggerDownload(fileName: string, content: string): void {
  const blob = new Blob([content], { type: "text/markdown;charset=utf-8" });
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement("a");
  anchor.href = url;
  anchor.download = fileName;
  anchor.click();
  URL.revokeObjectURL(url);
}

export default function ArticleEditor() {
  const { t, lang } = useI18n();
  const { resolvedMode } = useTheme();
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const isEdit = Boolean(id);

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [dirty, setDirty] = useState(false);
  const [types, setTypes] = useState<ArticleType[]>([]);
  const [tagOptions, setTagOptions] = useState<TagItem[]>([]);
  const [title, setTitle] = useState("");
  const [coverImg, setCoverImg] = useState("");
  const [content, setContent] = useState("");
  const [articleTypeID, setArticleTypeID] = useState("");
  const [status, setStatus] = useState(1);
  const [publishLocal, setPublishLocal] = useState("");
  const [isPinned, setIsPinned] = useState(false);
  const [summary, setSummary] = useState("");
  const [seoDescription, setSeoDescription] = useState("");
  const [tagNames, setTagNames] = useState<string[]>([]);
  const [aiLoading, setAiLoading] = useState<string | null>(null);
  const [importing, setImporting] = useState(false);
  const fileInputRef = useRef<HTMLInputElement | null>(null);

  // 修改人：fgz
  // 修改时间：2026-12-05 16:42
  // 修改内容：原来加载 effect 依赖 t，切换语言会重新拉详情并覆盖未保存内容；
  //           改为 tRef 提供最新文案，effect 只依赖文章 id，并在同一文章已编辑时拒绝覆盖。
  const tRef = useRef(t);
  tRef.current = t;
  const dirtyRef = useRef(dirty);
  dirtyRef.current = dirty;
  const loadedIdRef = useRef<string | undefined>(undefined);

  useEffect(() => {
    let disposed = false;

    const load = async (): Promise<void> => {
      setLoading(true);
      try {
        const [typeList, tagList, detail] = await Promise.all([
          getArticleTypes(),
          getTagList().catch(() => []),
          id ? getArticleDetail(id, false) : Promise.resolve(undefined),
        ]);
        if (disposed) {
          return;
        }
        // 同一篇文章已经编辑过时，不再用服务端数据覆盖本地草稿。
        if (id && loadedIdRef.current === id && dirtyRef.current) {
          return;
        }
        setTypes(typeList);
        setTagOptions(tagList);
        if (id) {
          if (!detail) {
            message.error(tRef.current("editor.loadError"));
            navigate("/creation", { replace: true });
            return;
          }
          setTitle(detail.title ?? "");
          setCoverImg(detail.coverImg ?? "");
          setContent(detail.content ?? "");
          setArticleTypeID(detail.articleTypeID ?? typeList[0]?.id ?? "");
          setStatus(detail.status ?? 1);
          setPublishLocal(toLocalInput(detail.publishTime));
          setIsPinned(Boolean(detail.isPinned));
          setSummary(detail.summary ?? "");
          setSeoDescription(detail.seoDescription ?? "");
          setTagNames((detail.tags ?? []).map((tag) => tag.name ?? "").filter(Boolean));
          loadedIdRef.current = id;
        } else {
          setArticleTypeID(typeList[0]?.id ?? "");
        }
      } catch (error) {
        if (!disposed) {
          message.error(
            error instanceof Error ? error.message : tRef.current("editor.loadError")
          );
        }
      } finally {
        if (!disposed) {
          setLoading(false);
          // 只有未被用户编辑过时才清除 dirty，避免异步加载结束抹掉未保存标记。
          if (!dirtyRef.current) {
            setDirty(false);
          }
        }
      }
    };

    void load();
    return () => {
      disposed = true;
    };
  }, [id, navigate]);

  useEffect(() => {
    const handler = (event: BeforeUnloadEvent): void => {
      if (dirty) {
        event.preventDefault();
        event.returnValue = "";
      }
    };
    window.addEventListener("beforeunload", handler);
    return () => window.removeEventListener("beforeunload", handler);
  }, [dirty]);

  const typeOptions = useMemo(
    () => types.map((item) => ({ label: item.name, value: item.id })),
    [types]
  );

  const statusOptions = useMemo(
    () => [
      { label: t("editor.statusDraft"), value: 0 },
      { label: t("editor.statusPublished"), value: 1 },
      { label: t("editor.statusScheduled"), value: 2 },
    ],
    [t]
  );

  const existingTagOptions = useMemo(() => {
    const names = new Set(tagOptions.map((tag) => tag.name));
    const extra = tagNames.filter((name) => !names.has(name)).map((name) => ({ id: `new-${name}`, name }));
    return [...tagOptions, ...extra].map((tag) => ({ label: `#${tag.name}`, value: tag.name }));
  }, [tagOptions, tagNames]);

  const markDirty = (): void => {
    if (!dirty) {
      setDirty(true);
    }
  };

  const goBack = useCallback((): void => {
    if (!dirty) {
      navigate("/creation");
      return;
    }
    Modal.confirm({
      title: t("common.confirm"),
      content: t("editor.unsaved"),
      okText: t("common.confirm"),
      cancelText: t("common.cancel"),
      onOk: () => navigate("/creation"),
    });
  }, [dirty, navigate, t]);

  const handleSave = async (): Promise<void> => {
    if (!title.trim()) {
      message.warning(t("editor.titleRequired"));
      return;
    }
    if (types.length === 0) {
      message.warning(t("editor.noTypes"));
      return;
    }
    if (!articleTypeID) {
      message.warning(t("editor.typeRequired"));
      return;
    }
    if (status === 2 && !publishLocal) {
      message.warning(t("editor.publishTimeRequired"));
      return;
    }

    setSaving(true);
    try {
      const payload = {
        title: title.trim(),
        coverImg: coverImg.trim() || undefined,
        content,
        articleTypeID,
        status,
        publishTime: publishLocal ? new Date(publishLocal).toISOString() : undefined,
        isPinned,
        summary: summary.trim(),
        seoDescription: seoDescription.trim(),
        tagNames: tagNames.map((name) => name.trim()).filter(Boolean),
      };
      if (isEdit && id) {
        await editArticle({ id, ...payload });
      } else {
        await addArticle(payload);
      }
      setDirty(false);
      message.success(t("editor.saveSuccess"));
      navigate("/creation", { replace: true });
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("editor.saveError"));
    } finally {
      setSaving(false);
    }
  };

  const handleAiGenerate = async (type: "summary" | "seo" | "tags"): Promise<void> => {
    if (!title.trim() && !content.trim()) {
      message.warning(t("editor.aiNeedContent"));
      return;
    }
    setAiLoading(type);
    try {
      const result = await generateAiContent({ type, title: title.trim(), content });
      if (!result?.result) {
        return;
      }
      if (type === "summary") {
        setSummary(result.result);
      } else if (type === "seo") {
        setSeoDescription(result.result);
      } else {
        const incoming = (result.tags?.length ? result.tags : result.result.split(/[,，]/))
          .map((name) => name.trim())
          .filter(Boolean);
        setTagNames((current) => {
          const merged = [...current];
          incoming.forEach((name) => {
            if (!merged.some((item) => item.toLowerCase() === name.toLowerCase())) {
              merged.push(name);
            }
          });
          return merged.slice(0, 10);
        });
      }
      markDirty();
      message.success(t("editor.aiSuccess"));
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("editor.aiError"));
    } finally {
      setAiLoading(null);
    }
  };

  const handleImportFile = async (event: ChangeEvent<HTMLInputElement>): Promise<void> => {
    const file = event.target.files?.[0];
    event.target.value = "";
    if (!file) {
      return;
    }
    if (file.size > 500_000) {
      message.warning(t("editor.importTooLarge"));
      return;
    }
    setImporting(true);
    try {
      const text = await file.text();
      const result = await importArticleMarkdown({
        fileName: file.name,
        markdown: text,
        articleTypeID: articleTypeID || undefined,
        status: 0,
      });
      if (result?.id) {
        setDirty(false);
        message.success(t("editor.importSuccess"));
        navigate(`/creation/edit/${result.id}`, { replace: true });
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("editor.importError"));
    } finally {
      setImporting(false);
    }
  };

  const handleExport = async (): Promise<void> => {
    if (!isEdit || !id) {
      return;
    }
    try {
      const result = await exportArticleMarkdown(id);
      if (result) {
        triggerDownload(result.fileName || "article.md", result.markdown);
        message.success(t("editor.exportSuccess"));
      }
    } catch (error) {
      message.error(error instanceof Error ? error.message : t("editor.exportError"));
    }
  };

  return (
    <div id="article-editor">
      <div className="editor-header">
        <div className="editor-heading">
          <Button type="text" icon={<ArrowLeftOutlined />} onClick={goBack}>
            {t("editor.back")}
          </Button>
          <h2>{isEdit ? t("editor.editTitle") : t("editor.newTitle")}</h2>
        </div>
        <Button
          type="primary"
          size="large"
          icon={<SaveOutlined />}
          loading={saving}
          disabled={types.length === 0}
          onClick={() => void handleSave()}
        >
          {t("editor.save")}
        </Button>
      </div>

      <Spin spinning={loading}>
        <div className="editor-card">
          <div className="editor-row">
            <div className="editor-field editor-field-grow">
              <label>{t("editor.title")}</label>
              <Input
                size="large"
                maxLength={100}
                showCount
                value={title}
                placeholder={t("editor.titlePlaceholder")}
                onChange={(event) => {
                  setTitle(event.target.value);
                  markDirty();
                }}
              />
            </div>
            <div className="editor-field editor-field-type">
              <label>{t("editor.type")}</label>
              {types.length > 0 ? (
                <Select
                  size="large"
                  value={articleTypeID || undefined}
                  placeholder={t("editor.typePlaceholder")}
                  options={typeOptions}
                  onChange={(value) => {
                    setArticleTypeID(value);
                    markDirty();
                  }}
                  style={{ width: "100%" }}
                />
              ) : (
                <Alert type="warning" showIcon message={t("editor.noTypes")} />
              )}
            </div>
          </div>

          <div className="editor-row">
            <div className="editor-field editor-field-grow">
              <label>{t("editor.status")}</label>
              <Space wrap>
                <Select
                  value={status}
                  options={statusOptions}
                  onChange={(value) => {
                    setStatus(value);
                    markDirty();
                  }}
                  style={{ minWidth: 160 }}
                />
                {status === 2 ? (
                  <Input
                    type="datetime-local"
                    value={publishLocal}
                    aria-label={t("editor.publishTime")}
                    onChange={(event) => {
                      setPublishLocal(event.target.value);
                      markDirty();
                    }}
                    style={{ width: 210 }}
                  />
                ) : null}
              </Space>
            </div>
            <div className="editor-field editor-field-type">
              <label>{t("editor.pinned")}</label>
              <div className="editor-switch-row">
                <Switch
                  checked={isPinned}
                  onChange={(checked) => {
                    setIsPinned(checked);
                    markDirty();
                  }}
                />
                <span>{isPinned ? t("editor.pinnedOn") : t("editor.pinnedOff")}</span>
              </div>
            </div>
          </div>

          <div className="editor-field">
            <label>
              {t("editor.tags")}
              <Button
                size="small"
                type="link"
                icon={<RobotOutlined />}
                loading={aiLoading === "tags"}
                onClick={() => void handleAiGenerate("tags")}
              >
                {t("editor.aiTags")}
              </Button>
            </label>
            <Select
              mode="tags"
              allowClear
              value={tagNames}
              options={existingTagOptions}
              placeholder={t("editor.tagsPlaceholder")}
              tokenSeparators={[",", "，"]}
              maxTagCount="responsive"
              onChange={(values) => {
                setTagNames(values.map((value) => value.trim()).filter(Boolean).slice(0, 10));
                markDirty();
              }}
              style={{ width: "100%" }}
            />
          </div>

          <div className="editor-field">
            <label>
              <PictureOutlined /> {t("editor.cover")}
            </label>
            <Input
              value={coverImg}
              placeholder={t("editor.coverPlaceholder")}
              onChange={(event) => {
                setCoverImg(event.target.value);
                markDirty();
              }}
            />
          </div>

          {coverImg.trim() ? (
            <div className="editor-cover-preview">
              <Tag color="blue">{t("editor.coverPreview")}</Tag>
              <img src={coverImg.trim()} alt={t("editor.coverPreview")} />
            </div>
          ) : null}

          <div className="editor-field">
            <label>
              {t("editor.summary")}
              <Button
                size="small"
                type="link"
                icon={<RobotOutlined />}
                loading={aiLoading === "summary"}
                onClick={() => void handleAiGenerate("summary")}
              >
                {t("editor.aiSummary")}
              </Button>
            </label>
            <Input.TextArea
              rows={2}
              maxLength={500}
              showCount
              value={summary}
              placeholder={t("editor.summaryPlaceholder")}
              onChange={(event) => {
                setSummary(event.target.value);
                markDirty();
              }}
            />
          </div>

          <div className="editor-field">
            <label>
              {t("editor.seoDescription")}
              <Button
                size="small"
                type="link"
                icon={<RobotOutlined />}
                loading={aiLoading === "seo"}
                onClick={() => void handleAiGenerate("seo")}
              >
                {t("editor.aiSeo")}
              </Button>
            </label>
            <Input
              maxLength={300}
              showCount
              value={seoDescription}
              placeholder={t("editor.seoDescriptionPlaceholder")}
              onChange={(event) => {
                setSeoDescription(event.target.value);
                markDirty();
              }}
            />
          </div>

          <div className="editor-field">
            <label>
              {t("editor.content")}
              <span className="editor-char-count">{t("editor.charCount", undefined, { count: content.length })}</span>
            </label>
            <MdEditor
              value={content}
              onChange={(value) => {
                setContent(value);
                markDirty();
              }}
              theme={resolvedMode}
              language={lang === "zh" ? "zh-CN" : lang === "de" ? "de-DE" : lang === "ja" ? "ja-JP" : "en-US"}
              placeholder={t("editor.contentPlaceholder")}
              style={{ height: 520 }}
            />
          </div>

          <div className="editor-footer">
            <input
              ref={fileInputRef}
              type="file"
              accept=".md,.markdown,.txt"
              hidden
              onChange={(event) => void handleImportFile(event)}
            />
            <Space wrap>
              <Button
                icon={<ImportOutlined />}
                loading={importing}
                onClick={() => fileInputRef.current?.click()}
              >
                {t("editor.importMarkdown")}
              </Button>
              {isEdit ? (
                <Button icon={<ExportOutlined />} onClick={() => void handleExport()}>
                  {t("editor.exportMarkdown")}
                </Button>
              ) : null}
              <Button onClick={goBack}>{t("common.cancel")}</Button>
              <Button
                type="primary"
                loading={saving}
                disabled={types.length === 0}
                onClick={() => void handleSave()}
              >
                {t("editor.save")}
              </Button>
            </Space>
          </div>
        </div>
      </Spin>
    </div>
  );
}
