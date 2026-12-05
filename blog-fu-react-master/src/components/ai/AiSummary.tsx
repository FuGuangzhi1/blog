import { useEffect, useRef, useState } from "react";
import { Button, Spin } from "antd";
import { CloseOutlined, ReloadOutlined, RobotOutlined } from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { streamAiChat } from "../../services/ai";
import "./aiSummary.scss";

// 新增人：fgz
// 新增时间：2026-12-05 10:30
// 新增内容：文章 AI 导读。点击后把当前文章交给 AI 生成 3-5 条要点，
//           流式展示，不跳转页面。
export function AiSummary({ articleId }: { articleId: string }) {
  const { t } = useI18n();
  const [open, setOpen] = useState(false);
  const [loading, setLoading] = useState(false);
  const [summary, setSummary] = useState("");
  const [error, setError] = useState("");
  const controllerRef = useRef<AbortController | null>(null);

  useEffect(() => {
    setOpen(false);
    setSummary("");
    setError("");
    controllerRef.current?.abort();
  }, [articleId]);

  useEffect(
    () => () => {
      controllerRef.current?.abort();
    },
    []
  );

  const start = (): void => {
    if (loading) {
      return;
    }
    setOpen(true);
    setLoading(true);
    setSummary("");
    setError("");
    const controller = new AbortController();
    controllerRef.current = controller;
    void streamAiChat({
      articleId,
      mode: "summary",
      messages: [{ role: "user", content: t("ai.summaryPrompt") }],
      signal: controller.signal,
      onDelta: (delta) => setSummary((value) => value + delta),
      onError: (message) => setError(message),
    })
      .catch((err: unknown) => {
        if (err instanceof DOMException && err.name === "AbortError") {
          return;
        }
        setError(err instanceof Error ? err.message : t("ai.requestFailed"));
      })
      .finally(() => {
        setLoading(false);
        controllerRef.current = null;
      });
  };

  if (!open) {
    return (
      <div className="ai-summary-entry">
        <Button icon={<RobotOutlined />} onClick={start}>
          {t("ai.summaryButton")}
        </Button>
        <span>{t("ai.summaryHint")}</span>
      </div>
    );
  }

  return (
    <section className="ai-summary-card">
      <header>
        <span className="ai-summary-title">
          <RobotOutlined /> {t("ai.summaryTitle")}
        </span>
        <span className="ai-summary-actions">
          <Button
            type="text"
            size="small"
            icon={<ReloadOutlined />}
            onClick={start}
            disabled={loading}>
            {t("ai.summaryRetry")}
          </Button>
          <Button
            type="text"
            size="small"
            icon={<CloseOutlined />}
            onClick={() => {
              controllerRef.current?.abort();
              setOpen(false);
            }}
          />
        </span>
      </header>
      <div className="ai-summary-body">
        {summary ? <p>{summary}</p> : null}
        {loading ? (
          <div className="ai-summary-loading">
            <Spin size="small" /> {t("ai.summaryLoading")}
          </div>
        ) : null}
        {error ? <div className="ai-summary-error">{error}</div> : null}
      </div>
    </section>
  );
}
