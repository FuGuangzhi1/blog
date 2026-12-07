import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Alert, Button, Input, Modal, Select, Space, Spin, Tag, message } from "antd";
import { ArrowLeftOutlined, PictureOutlined, SaveOutlined } from "@ant-design/icons";
import { MdEditor } from "md-editor-rt";
import "md-editor-rt/lib/style.css";
import { useI18n } from "../../i18n/I18nContext";
import { useTheme } from "../../theme/ThemeContext";
import { addArticle, editArticle, getArticleDetail, getArticleTypes } from "../../services/blog";
import { ArticleType } from "../../types/blog";
import "./creation.scss";

// 新增人：fgz
// 新增时间：2026-12-04 10:24
// 新增内容：Markdown 写文章 / 编辑文章页。支持标题、分类、封面地址与正文编辑，
//           新建走 addArticle，编辑走 editArticle，并带有未保存提醒。
// 修改人：fgz
// 修改时间：2026-12-04 11:10
// 修改内容：适配 md-editor-rt 7（具名导出 + value 属性），并让编辑器跟随全站深色主题。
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
  const [title, setTitle] = useState("");
  const [coverImg, setCoverImg] = useState("");
  const [content, setContent] = useState("");
  const [articleTypeID, setArticleTypeID] = useState("");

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
        const [typeList, detail] = await Promise.all([
          getArticleTypes(),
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

    setSaving(true);
    try {
      const payload = {
        title: title.trim(),
        coverImg: coverImg.trim() || undefined,
        content,
        articleTypeID,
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
            <label>{t("editor.content")}</label>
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
            <Space>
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
