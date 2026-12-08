import { useEffect, useRef, useState } from "react";
import { useSearchParams } from "react-router-dom";
import { Button, Drawer, Input, Spin } from "antd";
import {
  DeleteOutlined,
  RobotOutlined,
  SendOutlined,
  StopOutlined,
} from "@ant-design/icons";
import { useI18n } from "../../i18n/I18nContext";
import { AiMessage, streamAiChat } from "../../services/ai";
import "./aiAssistant.scss";

// 新增人：fgz
// 新增时间：2026-12-05 10:30
// 新增内容：博客前台 AI 助手。固定右下角入口，抽屉内流式对话；
//           自动把 URL 中的 articleId 作为上下文，回答时引用相关文章。
interface ChatItem extends AiMessage {
  id: string;
  pending?: boolean;
}

export function AiAssistant() {
  const { t } = useI18n();
  const [searchParams] = useSearchParams();
  const articleId = searchParams.get("articleId") ?? undefined;
  const [open, setOpen] = useState(false);
  const [input, setInput] = useState("");
  const [streaming, setStreaming] = useState(false);
  const [error, setError] = useState("");
  const [messages, setMessages] = useState<ChatItem[]>([
    { id: "welcome", role: "assistant", content: t("ai.welcome") },
  ]);
  const scrollRef = useRef<HTMLDivElement>(null);
  const controllerRef = useRef<AbortController | null>(null);

  // 修改人：fgz
  // 修改时间：2026-12-08 10:30
  // 修改内容：组件卸载时中止进行中的流式请求，避免请求泄漏和卸载后继续更新状态。
  useEffect(() => {
    return () => {
      controllerRef.current?.abort();
      controllerRef.current = null;
    };
  }, []);

  useEffect(() => {
    if (open) {
      requestAnimationFrame(() => {
        const container = scrollRef.current;
        if (container) {
          container.scrollTop = container.scrollHeight;
        }
      });
    }
  }, [open, messages]);

  const send = (text?: string): void => {
    const content = (text ?? input).trim();
    if (!content || streaming) {
      return;
    }
    setInput("");
    setError("");
    const nextMessages: ChatItem[] = [
      ...messages,
      { id: `user-${Date.now()}`, role: "user", content },
    ];
    const assistantId = `assistant-${Date.now()}`;
    setMessages([
      ...nextMessages,
      { id: assistantId, role: "assistant", content: "", pending: true },
    ]);
    setStreaming(true);

    const history = nextMessages
      .filter((item) => item.content)
      .slice(-10)
      .map((item) => ({ role: item.role, content: item.content }));

    const controller = new AbortController();
    controllerRef.current = controller;
    void streamAiChat({
      messages: history,
      articleId,
      signal: controller.signal,
      onDelta: (delta) => {
        setMessages((items) =>
          items.map((item) =>
            item.id === assistantId
              ? { ...item, content: item.content + delta, pending: false }
              : item
          )
        );
      },
      onError: (message) => {
        setError(message);
        setMessages((items) =>
          items.map((item) =>
            item.id === assistantId
              ? {
                  ...item,
                  pending: false,
                  content: item.content || message,
                }
              : item
          )
        );
      },
    })
      .catch((err: unknown) => {
        if (err instanceof DOMException && err.name === "AbortError") {
          return;
        }
        setError(err instanceof Error ? err.message : t("ai.requestFailed"));
      })
      .finally(() => {
        setStreaming(false);
        controllerRef.current = null;
        setMessages((items) =>
          items.map((item) =>
            item.id === assistantId ? { ...item, pending: false } : item
          )
        );
      });
  };

  const stop = (): void => {
    controllerRef.current?.abort();
    setStreaming(false);
  };

  const clear = (): void => {
    stop();
    setError("");
    setMessages([{ id: "cleared", role: "assistant", content: t("ai.cleared") }]);
  };

  return (
    <>
      <button type="button" className="blog-ai-fab" onClick={() => setOpen(true)}>
        <RobotOutlined />
        <span>{t("ai.assistantButton")}</span>
      </button>

      <Drawer
        open={open}
        onClose={() => setOpen(false)}
        width={430}
        className="blog-ai-drawer"
        title={
          <span className="ai-drawer-title">
            <RobotOutlined /> {t("ai.assistantTitle")}
          </span>
        }
        extra={
          <Button type="text" size="small" icon={<DeleteOutlined />} onClick={clear}>
            {t("ai.clear")}
          </Button>
        }
      >
        <div className="blog-ai-panel">
          <div className="ai-context-bar">
            <span className="ai-context-dot" />
            <span>
              {articleId ? t("ai.contextArticle") : t("ai.contextSite")}
            </span>
          </div>

          <div className="ai-message-list" ref={scrollRef}>
            {messages.map((message, index) => (
              <div
                key={`${message.role}-${index}`}
                className={`ai-message ${message.role === "user" ? "is-user" : ""}`}
              >
                <div className="ai-avatar">
                  {message.role === "assistant" ? <RobotOutlined /> : "U"}
                </div>
                <div className={`ai-bubble ${message.pending ? "is-pending" : ""}`}>
                  {message.content || t("ai.thinking")}
                  {message.pending ? <Spin size="small" className="ai-typing" /> : null}
                </div>
              </div>
            ))}
          </div>

          {error ? <div className="ai-error">{error}</div> : null}

          {messages.length <= 1 ? (
            <div className="ai-suggestions">
              {[t("ai.suggest1"), t("ai.suggest2"), t("ai.suggest3")].map((suggestion) => (
                <button key={suggestion} type="button" onClick={() => send(suggestion)}>
                  {suggestion}
                </button>
              ))}
            </div>
          ) : null}

          <div className="ai-composer">
            <Input.TextArea
              rows={2}
              value={input}
              disabled={streaming}
              placeholder={t("ai.placeholder")}
              onChange={(event) => setInput(event.target.value)}
              onKeyDown={(event) => {
                if (event.key === "Enter" && !event.shiftKey) {
                  event.preventDefault();
                  send();
                }
              }}
            />
            <div className="ai-composer-actions">
              {streaming ? (
                <Button size="small" icon={<StopOutlined />} onClick={stop}>
                  {t("ai.stop")}
                </Button>
              ) : null}
              <Button
                type="primary"
                size="small"
                icon={<SendOutlined />}
                disabled={!input.trim() || streaming}
                onClick={() => send()}
              >
                {t("ai.send")}
              </Button>
            </div>
          </div>
        </div>
      </Drawer>
    </>
  );
}
